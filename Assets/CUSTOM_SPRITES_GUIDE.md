# Custom Sprites and Animation Setup Guide

This guide will help you set up your own character sprites and walking animations in Unity.

## Quick Setup

1. **Run the auto-setup** by adding the `GameSetup` script to an empty GameObject
2. **Select the Player GameObject** in the scene
3. **Add your sprites** to the `CustomCharacterSetup` component in the Inspector
4. **Adjust settings** as needed

## Detailed Setup Instructions

### Step 1: Prepare Your Sprites

#### For Idle Sprite:
- Create a single sprite showing your character standing still
- Recommended size: 32x32, 64x64, or 128x128 pixels
- Format: PNG with transparency
- Import into Unity's Assets folder

#### For Walking Animation:
- Create multiple sprites showing your character in different walking poses
- Typical walking animation has 4-8 frames
- All sprites should be the same size
- Name them consistently (e.g., "walk_1", "walk_2", "walk_3", etc.)

### Step 2: Import Sprites into Unity

1. **Create a Sprites folder** in your Assets
2. **Drag your sprite files** into the folder
3. **Select each sprite** and in the Inspector:
   - Set **Texture Type** to "Sprite (2D and UI)"
   - Set **Sprite Mode** to "Single"
   - Set **Pixels Per Unit** to match your sprite size (e.g., 32 for 32x32 sprites)
   - Click **Apply**

### Step 3: Set Up the Character

1. **Select the Player GameObject** in your scene
2. **Find the CustomCharacterSetup component** in the Inspector
3. **Assign your sprites:**
   - Drag your idle sprite to the **Idle Sprite** field
   - Set the **Walk Sprites** array size to match your animation frames
   - Drag each walking sprite into the array slots in order

### Step 4: Adjust Settings

#### Animation Settings:
- **Animation Speed**: How fast the walking animation plays (default: 8)
  - Higher values = faster animation
  - Lower values = slower animation

#### Character Size:
- **Character Scale**: Adjust the size of your character (default: 1,1,1)
  - Increase to make character bigger
  - Decrease to make character smaller

#### Collider Settings:
- **Collider Size**: Should match your sprite size
  - For 32x32 sprites: try 1x1
  - For 64x64 sprites: try 2x2
  - Adjust based on how your sprite looks in the scene

## Example Sprite Setup

### Simple 4-Frame Walking Animation:
```
Walk Sprites Array:
[0] walk_1.png (left foot forward)
[1] walk_2.png (standing)
[2] walk_3.png (right foot forward)
[3] walk_4.png (standing)
```

### Settings for 32x32 Pixel Art:
- **Character Scale**: 1, 1, 1
- **Collider Size**: 1, 1
- **Animation Speed**: 8
- **Pixels Per Unit**: 32

## Troubleshooting

### Character appears too big/small:
- Adjust the **Character Scale** in CustomCharacterSetup
- Check the **Pixels Per Unit** setting on your sprites

### Animation plays too fast/slow:
- Adjust the **Animation Speed** in CustomCharacterSetup
- Higher values = faster animation

### Character falls through platform:
- Adjust the **Collider Size** to match your sprite
- Make sure the platform is on the "Ground" layer (layer 6)

### Sprites don't show up:
- Make sure sprites are set to "Sprite (2D and UI)" texture type
- Check that the SpriteRenderer component is enabled
- Verify sprites are assigned in the CustomCharacterSetup component

### Animation doesn't work:
- Make sure you have sprites in the **Walk Sprites** array
- Check that the **Idle Sprite** is assigned
- Verify the **Animation Speed** is greater than 0

## Advanced Tips

### Creating Sprite Sheets:
If you have a sprite sheet (multiple sprites in one image):
1. Import the sprite sheet
2. Set **Texture Type** to "Sprite (2D and UI)"
3. Set **Sprite Mode** to "Multiple"
4. Click **Sprite Editor**
5. Use **Slice** to automatically cut the sprites
6. Apply the changes

### Optimizing Performance:
- Use power-of-2 sprite sizes (32, 64, 128, 256)
- Keep sprite counts low for walking animations (4-8 frames)
- Use compressed texture formats for mobile

### Creating Custom Animations:
You can extend the system by:
1. Adding more sprite arrays (run, jump, attack, etc.)
2. Modifying the PlayerController to handle different animation states
3. Adding animation triggers based on game events

## File Structure Example

```
Assets/
├── Sprites/
│   ├── Character/
│   │   ├── idle.png
│   │   ├── walk_1.png
│   │   ├── walk_2.png
│   │   ├── walk_3.png
│   │   └── walk_4.png
│   └── Platform/
│       └── platform.png
├── Scripts/
│   ├── PlayerController.cs
│   ├── CustomCharacterSetup.cs
│   └── GameSetup.cs
└── Scenes/
    └── SampleScene.unity
```

## Testing Your Setup

1. **Play the scene**
2. **Use A/D keys** to move left/right
3. **Watch for:**
   - Character flips when changing direction
   - Walking animation plays when moving
   - Returns to idle when standing still
   - Character size looks appropriate
   - Collision with platform works correctly

If everything works, you've successfully set up custom sprites and animations!
