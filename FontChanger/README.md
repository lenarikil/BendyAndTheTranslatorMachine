# Font Changer Plugin for Bendy and the Ink Machine

## Problem Analysis

From the logs, the main issue is that your font file "dkdownwardfallrusbylyajka.ttf" uses CFF/PostScript outlines (OTTO format) which Unity's Font class cannot render properly. This causes:

1. The plugin detects the font format and warns about CFF outlines
2. Unity's Font class fails to create a material/texture for the font
3. While FontEngine works around this, the replacement text may not display correctly

## Solution

Convert your font from CFF/PostScript format to TrueType format:

### Method 1: Using FontForge (Free)
1. Download and install FontForge from https://fontforge.org/
2. Open your font file in FontForge
3. Go to Element → Font Info → General and ensure it's set to TrueType
4. Save as a new .ttf file

### Method 2: Using Online Converter
1. Visit https://convertio.co/ttf-otf/
2. Upload your .otf font file
3. Download the converted .ttf file

### Method 3: Using FontTools (Command Line)
1. Install fonttools: `pip install fonttools`
2. Run: `fonttools cu2qu dkdownwardfallrusbylyajka.otf -o dkdownwardfallrusbylyajka_fixed.ttf`

## After Conversion
1. Replace the current font file with the converted one:
   `C:\Program Files (x86)\Steam\steamapps\common\Bendy and the Ink Machine\BepInEx\config\FontChanger\fonts\dkdownwardfallrusbylyajka.ttf`
2. Update fontconfig.json to point to the new file
3. Restart the game

## Expected Results
After conversion, the logs should show:
- No warning about CFF outlines
- Proper texture creation for the font
- Correct display of all characters instead of squares or atlases