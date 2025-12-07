# Mystical Jungle - ASCII Art Scene

A Unity 2D project featuring an animated ASCII art waterfall in a mystical jungle environment.

## Project Info

- **Unity Version**: 6000.3.0f1 (Unity 6.0.3)
- **Render Pipeline**: Universal Render Pipeline (URP) 2D
- **Input System**: New Input System 1.16.0

## Scene Overview

The **MysticalJungle** scene contains:

### ASCII Waterfall
- Dynamic, animated waterfall using TextMeshPro
- Real-time character animation creating flowing water effect
- Customizable width, height, scroll speed
- Uses ASCII characters: `|\/:~.':` for water flow and `*·~.,` for splash

### Scene Elements
- **Black sky background** with mystical teal lighting
- **Placeholder ferns** with gentle swaying animation
- **Layered structure** (Background, Midground, Foreground) for depth

## Scripts

### ASCIIWaterfall.cs
Located in `Assets/Scripts/ASCIIWaterfall.cs`

Generates and animates the waterfall using:
- Perlin noise for natural water patterns
- Frame-by-frame text updates
- Customizable character sets and colors

**Inspector Parameters:**
- `width` - Width in characters (default: 40)
- `height` - Height in characters (default: 30)
- `scrollSpeed` - Animation speed (default: 2)
- `waterChars` - Characters for flowing water
- `splashChars` - Characters for splash area

### ASCIIFern.cs
Located in `Assets/Scripts/ASCIIFern.cs`

Creates static fern ASCII art with gentle swaying:
- Predefined fern pattern
- Configurable color and sway parameters

**Inspector Parameters:**
- `width`, `height` - Dimensions
- `swaySpeed` - Speed of sway animation
- `swayAmount` - Rotation amount
- `fernColor` - Fern color tint

## How to Use

1. Open the project in Unity 6000.3.0f1
2. Open scene: `Assets/Scenes/MysticalJungle.unity`
3. Press Play to see the animated ASCII waterfall
4. Select `ASCII_Waterfall` GameObject to adjust parameters in real-time

## TextMeshPro Setup

The scripts automatically create TextMeshPro components. On first run, Unity may need to import TMP Essentials:
- Window → TextMeshPro → Import TMP Essential Resources

## Future Additions

Planned elements (placeholders exist):
- More fern varieties with varied ASCII patterns
- Rocks and ground elements
- Atmospheric mist/fog effects
- Additional jungle flora
- Ambient particle systems styled as ASCII

## Style Reference

The project aims for a text-mode portrait aesthetic similar to terminal/ASCII art, with:
- Monospace font rendering
- Character-based animation
- Mystical color palette (teals, greens, dark backgrounds)

