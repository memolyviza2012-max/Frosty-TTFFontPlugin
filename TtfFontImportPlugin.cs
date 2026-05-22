using Frosty.Core;
using Frosty.Core.Controls;
using FrostySdk;
using FrostySdk.Ebx;
using FrostySdk.Interfaces;
using FrostySdk.IO;
using FrostySdk.Managers;
using FrostySdk.Resources;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Media;

namespace TtfFontPlugin
{
    /// <summary>
    /// Custom AssetDefinition for UITtfAsset.
    /// Overrides the default import/export to support .ttf and .otf font files.
    ///
    /// ARCHITECTURE (discovered from live Frosty Editor):
    ///   EBX (UITtfAsset)
    ///     ├─ FontFamilyName = "EAS Sans"
    ///     └─ FontResource   = 0x10E7A28C018840F7  (ResRid, UInt64)
    ///                              │
    ///                              ▼
    ///                     ResAssetEntry (contains the actual font binary data)
    ///
    /// The FontResource field is a ResourceRef (UInt64 ResRid), NOT a GUID.
    /// We use AssetManager.GetResEntry(resRid) to get the ResAssetEntry,
    /// then GetRes() to read or ModifyRes() to write the font data.
    /// </summary>
    public class TtfFontAssetDefinition : AssetDefinition
    {
        // ─── Supported Import Types ────────────────────────────────────
        public override void GetSupportedImportTypes(List<AssetImportType> importTypes)
        {
            importTypes.Add(new AssetImportType("ttf", "TrueType Font"));
            importTypes.Add(new AssetImportType("otf", "OpenType Font"));
            base.GetSupportedImportTypes(importTypes);
        }

        // ─── Supported Export Types ────────────────────────────────────
        public override void GetSupportedExportTypes(List<AssetExportType> exportTypes)
        {
            exportTypes.Add(new AssetExportType("ttf", "TrueType Font (from Resource)"));
            base.GetSupportedExportTypes(exportTypes);
        }

        // ─── Export ────────────────────────────────────────────────────
        public override bool Export(EbxAssetEntry entry, string path, string filterType)
        {
            if (filterType == "ttf")
            {
                return ExportFontResource(entry, path);
            }
            return base.Export(entry, path, filterType);
        }

        // ─── Import ────────────────────────────────────────────────────
        public override bool Import(EbxAssetEntry entry, string path, AssetImportType filterType)
        {
            if (filterType.Extension == "ttf" || filterType.Extension == "otf")
            {
                return ImportTtfFont(entry, path);
            }
            return base.Import(entry, path, filterType);
        }

        // ═══════════════════════════════════════════════════════════════
        //  EXPORT: Read FontResource (ResRid) → Get Res data → Write .ttf
        // ═══════════════════════════════════════════════════════════════

        private bool ExportFontResource(EbxAssetEntry entry, string path)
        {
            try
            {
                EbxAsset asset = App.AssetManager.GetEbx(entry);
                dynamic root = asset.RootObject;

                // Read the FontResource property (ResourceRef / UInt64 ResRid)
                ulong resRid = GetFontResourceRid(root);

                if (resRid == 0)
                {
                    App.Logger.LogError("[TTF Font Plugin] FontResource ResRid is 0 or not found.");
                    return false;
                }

                App.Logger.Log("[TTF Font Plugin] FontResource ResRid: 0x" + resRid.ToString("X16"));

                // Get the ResAssetEntry from the AssetManager
                ResAssetEntry resEntry = App.AssetManager.GetResEntry(resRid);
                if (resEntry == null)
                {
                    App.Logger.LogError("[TTF Font Plugin] ResAssetEntry not found for ResRid 0x" + resRid.ToString("X16"));
                    return false;
                }

                App.Logger.Log("[TTF Font Plugin] Found ResAssetEntry: " + resEntry.Name
                    + " (Size: " + resEntry.Size + ", OrigSize: " + resEntry.OriginalSize + ")");

                // Read the resource data stream
                using (Stream resStream = App.AssetManager.GetRes(resEntry))
                {
                    if (resStream == null)
                    {
                        App.Logger.LogError("[TTF Font Plugin] Resource stream is null.");
                        return false;
                    }

                    using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write))
                    {
                        resStream.CopyTo(fs);
                    }
                }

                App.Logger.Log("[TTF Font Plugin] Successfully exported font to: " + path);
                return true;
            }
            catch (Exception ex)
            {
                App.Logger.LogError("[TTF Font Plugin] Export failed: " + ex.Message);
                return false;
            }
        }

        // ═══════════════════════════════════════════════════════════════
        //  IMPORT: Read .ttf → ModifyRes(resRid, data) → Mark EBX modified
        // ═══════════════════════════════════════════════════════════════

        private bool ImportTtfFont(EbxAssetEntry entry, string path)
        {
            try
            {
                byte[] fontBytes = File.ReadAllBytes(path);
                if (fontBytes.Length < 12)
                {
                    App.Logger.LogError("[TTF Font Plugin] Font file is too small or corrupt.");
                    return false;
                }

                // Validate magic bytes: TTF = 0x00010000, OTF = 'OTTO' (0x4F54544F)
                uint magic = (uint)((fontBytes[0] << 24) | (fontBytes[1] << 16) | (fontBytes[2] << 8) | fontBytes[3]);
                if (magic != 0x00010000 && magic != 0x4F54544F)
                {
                    MessageBoxResult result = MessageBox.Show(
                        "The selected file does not appear to be a valid TrueType/OpenType font.\n" +
                        "Magic: 0x" + magic.ToString("X8") + "\n\nImport anyway?",
                        "TtfFontPlugin - Warning",
                        MessageBoxButton.YesNo, MessageBoxImage.Warning);
                    if (result != MessageBoxResult.Yes)
                        return false;
                }

                // ── Step 1: Load EBX and read ResRid ────────────────────
                EbxAsset asset = App.AssetManager.GetEbx(entry);
                dynamic root = asset.RootObject;

                ulong resRid = GetFontResourceRid(root);
                if (resRid == 0)
                {
                    App.Logger.LogError("[TTF Font Plugin] FontResource ResRid is 0 or not found. Cannot import.");
                    MessageBox.Show(
                        "Could not find FontResource reference in this asset.\n" +
                        "This asset may not be a valid font asset.",
                        "TtfFontPlugin - Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }

                App.Logger.Log("[TTF Font Plugin] Target ResRid: 0x" + resRid.ToString("X16"));

                // ── Step 2: Verify the ResAssetEntry exists ─────────────
                ResAssetEntry resEntry = App.AssetManager.GetResEntry(resRid);
                if (resEntry == null)
                {
                    App.Logger.LogError("[TTF Font Plugin] ResAssetEntry not found for ResRid 0x" + resRid.ToString("X16"));
                    return false;
                }

                App.Logger.Log("[TTF Font Plugin] Replacing resource: " + resEntry.Name
                    + " (Old size: " + resEntry.Size + " → New size: " + fontBytes.Length + ")");

                // ── Step 3: Replace the resource data ───────────────────
                // ModifyRes(ulong resRid, byte[] data, byte[] meta)
                // Pass null for meta to keep existing metadata
                App.AssetManager.ModifyRes(resRid, fontBytes, null);

                // ── Step 4: Mark EBX as modified too ────────────────────
                App.AssetManager.ModifyEbx(entry.Name, asset);

                string fontName = Path.GetFileNameWithoutExtension(path);
                App.Logger.Log("[TTF Font Plugin] Successfully imported '" + fontName + "' into " + entry.Name);

                MessageBox.Show(
                    "Font '" + fontName + "' imported successfully!\n\n" +
                    "Asset: " + entry.Name + "\n" +
                    "ResRid: 0x" + resRid.ToString("X16") + "\n" +
                    "Size: " + fontBytes.Length.ToString("N0") + " bytes\n\n" +
                    "Remember to save your project and export to .fbmod.",
                    "TtfFontPlugin", MessageBoxButton.OK, MessageBoxImage.Information);

                return true;
            }
            catch (Exception ex)
            {
                App.Logger.LogError("[TTF Font Plugin] Import failed: " + ex.Message);
                MessageBox.Show("Import failed:\n" + ex.Message,
                    "TtfFontPlugin - Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        // ═══════════════════════════════════════════════════════════════
        //  HELPER: Read FontResource ResRid from EBX root object
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// Reads the FontResource property (which is a ResourceRef / UInt64 ResRid)
        /// from the EBX root object. Tries multiple property names for compatibility.
        /// </summary>
        private ulong GetFontResourceRid(dynamic root)
        {
            string[] candidates = new string[]
            {
                "FontResource",
                "Resource",
                "Font"
            };

            object rootObj = (object)root;
            Type rootType = rootObj.GetType();

            foreach (string propName in candidates)
            {
                try
                {
                    PropertyInfo prop = rootType.GetProperty(propName);
                    if (prop == null) continue;

                    object val = prop.GetValue(rootObj, null);
                    if (val == null) continue;

                    // Case 1: Direct UInt64
                    if (val is ulong)
                    {
                        ulong rid = (ulong)val;
                        if (rid != 0) return rid;
                    }
                    // Case 2: Int64 (signed)
                    else if (val is long)
                    {
                        long signedVal = (long)val;
                        if (signedVal != 0) return (ulong)signedVal;
                    }
                    // Case 3: It might be a ResourceRef wrapper type
                    // Try to get its internal value
                    else
                    {
                        // Try reading a "ResourceId" or "Rid" sub-property
                        Type valType = val.GetType();

                        // Check if the type has an implicit conversion to ulong
                        try
                        {
                            ulong converted = Convert.ToUInt64(val);
                            if (converted != 0) return converted;
                        }
                        catch { }

                        // Try common sub-property names
                        string[] subProps = new string[] { "ResourceId", "Rid", "Value", "Id" };
                        foreach (string sp in subProps)
                        {
                            PropertyInfo subProp = valType.GetProperty(sp);
                            if (subProp != null)
                            {
                                object subVal = subProp.GetValue(val, null);
                                if (subVal != null)
                                {
                                    try
                                    {
                                        ulong rid = Convert.ToUInt64(subVal);
                                        if (rid != 0) return rid;
                                    }
                                    catch { }
                                }
                            }
                        }

                        // Last resort: try parsing the ToString() as hex
                        string str = val.ToString().Trim();
                        if (str.StartsWith("0x") || str.StartsWith("0X"))
                            str = str.Substring(2);

                        ulong parsed;
                        if (ulong.TryParse(str, System.Globalization.NumberStyles.HexNumber,
                            System.Globalization.CultureInfo.InvariantCulture, out parsed))
                        {
                            if (parsed != 0) return parsed;
                        }
                        if (ulong.TryParse(str, out parsed))
                        {
                            if (parsed != 0) return parsed;
                        }
                    }
                }
                catch
                {
                    // Property does not exist or cannot be read; continue.
                }
            }

            return 0;
        }
    }
}
