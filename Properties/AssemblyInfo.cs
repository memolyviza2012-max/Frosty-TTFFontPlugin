using Frosty.Core.Attributes;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows;
using TtfFontPlugin;

// ─── Plugin Metadata ───────────────────────────────────────────────
[assembly: PluginDisplayName("TTF Font Import Plugin")]
[assembly: PluginAuthor("MEA Thai Localization Team")]
[assembly: PluginVersion("1.0.0.0")]

// ─── COM Visibility ────────────────────────────────────────────────
[assembly: ComVisible(false)]
[assembly: Guid("d8e4f1a2-3b7c-4e5d-9a0f-1c2d3e4f5a6b")]

[assembly: ThemeInfo(
    ResourceDictionaryLocation.None,
    ResourceDictionaryLocation.SourceAssembly
)]

// ─── Asset Definition Registration ────────────────────────────────
// Register our custom TtfFontAssetDefinition for the UITtfAsset type.
// This replaces the default import/export behavior with one that
// supports .ttf and .otf font files.

// UITtfAsset is the Frostbite type name for individual font entries
// (e.g. Dev/UI/EASSanReg, Dev/UI/EASSanBol, etc.)
[assembly: RegisterAssetDefinition("UITtfAsset", typeof(TtfFontAssetDefinition))]

// UITtfFontFamilyAsset is the parent container type that groups
// Regular/Bold/Italic/BoldItalic variants.
[assembly: RegisterAssetDefinition("UITtfFontFamilyAsset", typeof(TtfFontAssetDefinition))]
