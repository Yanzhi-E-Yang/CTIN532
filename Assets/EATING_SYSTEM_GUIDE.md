# Eating System Setup Guide

This guide explains how to set up the eating system sprites and configure the eating mechanics in your Unity 2D project.

## Overview

The eating system allows your character to consume objects and change appearance based on what was eaten. The character will show an eating animation and then permanently change to a new sprite.

## Required Sprites

You'll need to prepare these sprites for the eating system:

1. **`eating.png`** - Sprite shown while the character is eating
2. **`rectangle.png`** - Sprite shown after eating a rectangle
3. **`triangle.png`** - Sprite shown after eating a triangle
4. **`shit.png`** - Sprite shown after eating shit

## Step-by-Step Setup

### 1. Prepare Your Sprites

1. **Create or find your sprite images** in PNG format
2. **Make sure they're the same size** as your character sprites for consistency
3. **Name them exactly**: `eating.png`, `rectangle.png`, `triangle.png`, `shit.png`

### 2. Import Sprites into Unity

1. **Drag your sprite files** into the Assets folder in Unity
2. **Select each sprite** in the Project window
3. **In the Inspector**, set these import settings:
   - **Texture Type**: Sprite (2D and UI)
   - **Sprite Mode**: Single
   - **Pixels Per Unit**: 32 (or match your other sprites)
   - **Filter Mode**: Point (for pixel art) or Bilinear (for smooth art)
   - **Compression**: None (for best quality) or your preferred setting

### 3. Assign Sprites to the Character

1. **Select your Player GameObject** in the scene
2. **Find the CustomCharacterSetup component** in the Inspector
3. **Expand the "Eating System Sprites" section**
4. **Drag your sprites** to the appropriate fields:
   - **Eating Sprite**: Drag `eating.png` here
   - **Rectangle Sprite**: Drag `rectangle.png` here
   - **Triangle Sprite**: Drag `triangle.png` here
   - **Shit Sprite**: Drag `shit.png` here

### 4. Configure Eating Settings

In the **PlayerController component**, you can adjust these eating settings:

- **Eating Duration**: How long the eating animation lasts (default: 1 second)
- **Eat Detection Range**: How far the character can detect edible objects (default: 1.5 units)
- **Edible Layer**: Which layer contains edible objects (default: layer 7)

### 5. Set Up Layers

Make sure you have the correct layers set up:

1. **Go to Edit > Project Settings > Tags and Layers**
2. **Set layer 7 to "Edible"**
3. **Make sure your edible objects are on layer 7**

## How to Use

### Basic Eating
1. **Move your character** near an edible object (Rectangle, Triangle, or Shit)
2. **Press E** to eat the object in front of you
3. **Watch the eating animation** (character shows eating sprite)
4. **See the transformation** (character changes to new sprite)

### Controls
- **E**: Eat objects in front of the character
- **Make sure you're facing the object** you want to eat

## Troubleshooting

### Character doesn't change sprite when eating
- **Check that all eating sprites are assigned** in CustomCharacterSetup
- **Verify the sprite names** match exactly
- **Make sure the sprites are properly imported** as Sprite type

### Can't eat objects
- **Check that edible objects are on layer 7**
- **Verify the Eat Detection Range** is large enough
- **Make sure you're facing the object** when pressing E

### Eating animation doesn't show
- **Check that the Eating Sprite is assigned**
- **Verify the Eating Duration** is greater than 0
- **Make sure the character is close enough** to the object

### Objects don't disappear after eating
- **Check that the EdibleObject script** is attached to the objects
- **Verify the EdibleType** is set correctly
- **Make sure the objects are on the correct layer**

## Advanced Configuration

### Custom Eating Animation
You can create a more complex eating animation by:
1. **Creating multiple eating sprites** for a frame-by-frame animation
2. **Modifying the PlayerController script** to cycle through eating sprites
3. **Adjusting the eating duration** to match your animation

### Different Eating Effects
You can extend the system by:
1. **Adding sound effects** when eating
2. **Creating particle effects** for different objects
3. **Adding health or score systems** based on what's eaten
4. **Creating temporary power-ups** after eating certain objects

### Multiple Edible Types
To add more edible types:
1. **Add new types** to the EdibleObject.EdibleType enum
2. **Add corresponding sprite fields** in PlayerController and CustomCharacterSetup
3. **Update the GetSpriteForEdibleType method** in PlayerController

## Tips

- **Test the eating range** by using the Scene view gizmos (yellow circle shows detection area)
- **Use consistent sprite sizes** for the best visual results
- **Consider the character's facing direction** when placing edible objects
- **Add visual feedback** like text or particles to make eating more satisfying
- **Balance the eating duration** - too short feels rushed, too long feels slow

## Example Setup

Here's a typical setup for the eating sprites:

```
CustomCharacterSetup Component:
├── Eating System Sprites
│   ├── Eating Sprite: eating.png
│   ├── Rectangle Sprite: rectangle.png
│   ├── Triangle Sprite: triangle.png
│   └── Shit Sprite: shit.png
└── Other settings...
```

PlayerController Component:
```
Eating System:
├── Eating Duration: 1.0
├── Eat Detection Range: 1.5
└── Edible Layer: 7
```

This setup will give you a fully functional eating system where your character can consume objects and transform based on what was eaten!
