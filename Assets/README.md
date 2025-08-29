# 2D Character Movement System

This Unity project includes a complete 2D character movement system with WASD controls, a platform to prevent the character from falling, and an eating mechanic.

## Features

- **WASD Movement**: Use A/D keys for horizontal movement, W key for jumping
- **Physics-based Movement**: Uses Rigidbody2D for realistic physics
- **Ground Detection**: Character can only jump when touching the ground
- **Platform System**: Static or moving platforms to stand on
- **Auto-Setup**: Automatically creates character and platform when scene starts
- **🍽️ Eating System**: Character can eat objects and change appearance based on what was eaten

## Setup Instructions

### Method 1: Edit Mode Setup (Recommended)
1. Create an empty GameObject in your scene
2. Add the `QuickSetup` script to it
3. The player, platform, and edible objects will be created immediately in Edit mode
4. You can now see and configure them without entering Play mode

### Method 2: Play Mode Setup
1. Create an empty GameObject in your scene
2. Add the `GameSetup` script to it
3. The script will automatically create the player and platform when you enter Play mode
4. Add the `EdibleObjectsSetup` script to create the edible objects

### Method 3: Manual Setup
1. **Create the Player:**
   - Create an empty GameObject named "Player"
   - Add these components:
     - `SpriteRenderer`
     - `Rigidbody2D` (set Gravity Scale to 3, freeze rotation)
     - `BoxCollider2D` (size: 1x1)
     - `PlayerController` script
     - `CustomCharacterSetup` script

2. **Create the Platform:**
   - Create an empty GameObject named "Platform"
   - Add these components:
     - `SpriteRenderer`
     - `BoxCollider2D` (size: 5x1)
     - `Platform` script
     - `PlatformSpriteGenerator` script
   - Set the layer to "Ground" (layer 6)

3. **Create Edible Objects:**
   - Create three empty GameObjects named "Rectangle", "Triangle", and "Shit"
   - Add these components to each:
     - `SpriteRenderer`
     - `BoxCollider2D`
     - `EdibleObject` script
   - Set the layer to "Edible" (layer 7)
   - Configure the `EdibleType` in the EdibleObject component

## Controls

- **A/D**: Move left/right
- **W**: Jump (only when grounded)
- **Space**: Alternative jump key
- **🍽️ E**: Eat objects in front of the character

## Scripts Overview

### PlayerController.cs
- Handles player input and movement
- Manages jumping mechanics
- Includes ground detection system
- **NEW**: Supports custom sprites and walking animations
- **🍽️ NEW**: Eating system with sprite changes

### Platform.cs
- Simple platform behavior
- Can be static or moving
- Configurable movement speed and distance

### CustomCharacterSetup.cs
- **NEW**: Easy setup for custom character sprites and animations
- Configure idle sprite and walking animation frames
- Adjustable animation speed and character size
- Automatic sprite flipping based on movement direction
- **🍽️ NEW**: Eating system sprites (eating, rectangle, triangle, shit)

### EdibleObject.cs
- **🍽️ NEW**: Defines edible objects that can be eaten
- Three types: Rectangle, Triangle, and Shit
- Automatic sprite generation based on type
- Handles eating mechanics and object destruction

### EdibleObjectsSetup.cs
- **🍽️ NEW**: Automatically creates the three edible objects in the scene
- Configurable positions and settings
- Can be called from Unity Editor context menu

### PlatformSpriteGenerator.cs
- Creates a simple colored rectangle sprite for platforms
- Customizable color and size

### QuickSetup.cs
- **🍽️ UPDATED**: Sets up everything immediately in Edit mode
- Creates player, platform, and edible objects with proper components
- Can be called from Unity Editor context menu
- One-click complete setup

### EditorGameSetup.cs
- Sets up the game immediately in Edit mode
- Creates player and platform with proper components
- Can be called from Unity Editor context menu
- Includes a checkbox for instant setup

### GameSetup.cs
- Sets up the game when entering Play mode
- Creates player and platform with proper components
- Can be called from Unity Editor context menu

## Customization

### Player Settings
- **Move Speed**: How fast the character moves horizontally
- **Jump Force**: How high the character jumps
- **Ground Check Radius**: Size of the ground detection area

### Platform Settings
- **Is Static**: Whether the platform moves or stays still
- **Move Speed**: How fast moving platforms travel
- **Move Distance**: How far moving platforms travel

### Visual Settings
- **Platform Color**: Color of the platform sprite
- **Platform Size**: Size of the platform sprite

### **NEW: Custom Character Sprites**
- **Idle Sprite**: Sprite shown when character is standing still
- **Walk Sprites**: Array of sprites for walking animation
- **Animation Speed**: How fast the walking animation plays
- **Character Scale**: Size of the character sprite
- **Collider Size**: Size of the character's collision box

### **🍽️ NEW: Eating System Sprites**
- **Eating Sprite**: Sprite shown while the character is eating
- **Rectangle Sprite**: Sprite shown after eating a rectangle
- **Triangle Sprite**: Sprite shown after eating a triangle
- **Shit Sprite**: Sprite shown after eating shit
- **Eating Duration**: How long the eating animation lasts
- **Eat Detection Range**: How far the character can detect edible objects

**See `CUSTOM_SPRITES_GUIDE.md` for detailed instructions on setting up custom sprites and animations!**

## 🍽️ Eating System

The eating system allows the character to consume objects and change appearance:

1. **Move near an edible object** (Rectangle, Triangle, or Shit)
2. **Press E** to eat the object in front of you
3. **Character changes to eating sprite** for the duration
4. **After eating, character changes to the corresponding sprite** based on what was eaten
5. **The eaten object disappears** from the scene

### Edible Objects
- **Rectangle**: Red square object
- **Triangle**: Green triangular object  
- **Shit**: Brown object

### How It Works
- The character detects edible objects in front of it using a detection range
- When E is pressed, the character stops moving and shows the eating sprite
- After the eating duration, the character's sprite changes permanently
- The eaten object is destroyed

## Troubleshooting

1. **Character falls through platform**: Make sure the platform has a BoxCollider2D and is set to the "Ground" layer
2. **Character can't jump**: Check that the ground check is positioned correctly and the ground layer is set properly
3. **Movement feels sluggish**: Adjust the move speed in the PlayerController component
4. **Character doesn't appear**: Make sure the CharacterSpriteGenerator script is attached and the character has a SpriteRenderer
5. **🍽️ Can't eat objects**: Make sure edible objects are on layer 7 and the character is facing them
6. **🍽️ Eating doesn't work**: Check that the eating sprites are assigned in CustomCharacterSetup

## Layer Setup

Make sure you have these layers set up in your Unity project:
1. Go to Edit > Project Settings > Tags and Layers
2. Set layer 6 to "Ground" (for platforms)
3. Set layer 7 to "Edible" (for edible objects)
4. Assign these layers to the appropriate objects

This ensures proper ground detection for the jumping mechanics and eating detection for the eating system.
