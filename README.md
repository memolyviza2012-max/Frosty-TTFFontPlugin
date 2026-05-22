# Frosty TTF Font Import/Export Plugin

**Frosty TTF Font Import/Export Plugin** is an extension for **Frosty Editor** (a modding tool for EA games utilizing the Frostbite Engine, such as Mass Effect: Andromeda, Dragon Age: Inquisition, FIFA, and Star Wars Battlefront). This plugin was developed to help modders easily **Import** and **Export** `.ttf` font files directly from the asset manager interface.

This plugin bridges a gap in the original Frosty Editor, which generally does not provide an easy, built-in way to extract or replace native `.ttf` font assets. Whether you are creating localization mods (like Thai, Arabic, or custom languages) or simply want to change the aesthetic font of the game, this plugin gives you full control.

With this tool, you can seamlessly extract *any* font hidden within the game files and inject your own custom fonts back into the game!

---

## 🛠️ Requirements
1. **[Frosty Editor](https://frostytoolsuite.com/)** (Version 1.0.6.3 or newer is recommended) - The core tool for opening and modifying Frostbite Engine games.
2. Any EA game running on the **Frostbite Engine** that uses `UITtfFontFamilyAsset` (e.g., Mass Effect: Andromeda, Dragon Age, FIFA, etc.).

## ✨ Features
- **Export TTF:** Right-click on any `UITtfFontFamilyAsset` inside Frosty Editor and select **Export to TTF** to extract the raw font file.
- **Import TTF:** Right-click on the same `UITtfFontFamilyAsset` and select **Import from TTF** to inject your modified or custom font file into the game.

## 🚀 Installation
1. Download the `TtfFontPlugin.dll` from the Releases page (or compile the source code yourself).
2. Place the `TtfFontPlugin.dll` file inside the `Plugins` folder located in your Frosty Editor directory.
3. Launch Frosty Editor. The plugin will be loaded automatically.

## 🎮 How to Use
1. Open Frosty Editor and load your game project.
2. Locate a font asset (typically found inside `UI` folders, or you can search for `font`).
3. Look for files with the type `UITtfFontFamilyAsset`.
4. **Right-click** on the asset. You will see two new context menu options:
   - `Export to TTF...`
   - `Import from TTF...`
5. Replace the font as desired, save your project, and launch the game to see the results!

---
*Created for the Modding Community. Special thanks to the Frosty Tool Suite developers.*
