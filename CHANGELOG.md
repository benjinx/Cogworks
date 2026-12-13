# Change Log

## 0.0.7
Total makeover.

Moved the item/equipment, stat, and level up systems to https://github.com/benjinx/Soulforge

Removed:
- NaughtyAttribute
- Item/Equipment system
- Stat system
- Level system
- Shared folders in relation to NaughtyAttribute

Added:
- Inspector Attribute Scripts
- Cinemachine dependency
- Kenney input prompt assets
- A simplified hitbox/hurt box (we've categorized the previous implementation as an advanced hitbox)
- A currency system with a wallet
- Full interaction system with a first person player interaction, and a 2D side scroller example
- Loot system with breakables, and a chest example
- A side scroller controller
- A third person controller with a paired camera
- Device manager reconfiguration and updates to the device specific displays
- Start of our rendering scripts with uv scrolling, and randomizing
- Addition utility scripts such as billboarding, and a debug logger for unity events

## 0.0.6
Rework of the state and statemachine. We're moving away from the multi-layered state system. It was over complicating things and we can accomplish the same thing with multiple versions of a normal state/statemachine setup.

## 0.0.5
Added: ExampleStateControllerEditor (Create one for each state controller), MouseManager, ControllerRumbler, GameManagerExample.

Removal of Hurtbox.

Relocation of DeviceManager to new Devices folder.

## 0.0.4
Added dependency for unity spline package.

Added SingletonManager, this is used to be able to easily create a singleton with a simple pattern.
```
private void Awake()
{
    if (!SingletonManager.CreateSingleton(this))
    {
        return;
    }
}
```

Addition of DeviceManager that will detect the currently active device, this is used for the new DeviceSpecificDisplay which is used to swap UI elements based on the currently active device (Mouse/Keyboard, Xbox Controller, Playstation Controller, or Switch Controller). There's another DeviceSpecificDisplay for the UIToolKit while using InputIconSet, but this is still in development.

Added Misc Trigger and Swap Trigger.
- Misc Trigger is used to trigger via unity event any OnTriggerEnter, OnTriggerExit, and OnTriggerStay
- Swap Tigger allows swapping between two GameObjects

Added UVScroller

## 0.0.3
Addition of the equipment system

Can create a scriptable object of an item (with stats), add it to an inventory, and equip an item.

Example can be used by adding "Warrior" and "Canvas" from the example photo to the scene and drop a reference from warrior on the player reference on "Stat Debugger UI" on the canvas in scene.

Added: 
- Scriptable objects - ItemBase, EquipmentBase, Various equipment types (ArmorBase, JewelryBase, OffHandBase, WeaponBase)
- EquipmentManager, EquipmentInstance, EquipmentHelpers
- Some example equipment
- Basic UI for an inventory and equipment
- Stat UI
- Naughty Attributes (https://github.com/dbrizov/NaughtyAttributes)

## 0.0.2
Project structure was changed, all folders came up one level.

Attributes folder was moved to Stats.

Changes to Stat:
- Stats now know what type of stat they are, this enum can be found in the StatManager, it has defaults for what you may want to use.

- Added a permanent value to stats as well, this is the value that's actually modified via a levelup, talent, or a permanent effect instead of the base value. This let's you be able to add/remove stats easier.

- Added: OnStatChanged, IncreaseByPercentage(int value), DecreaseByPercentage(int value), and RemoveAllModifiersFromSource(object source).

- GetValue updated to modify the final stat based on how the stat was modified, either flat, percentAdditive, or percentMultiplicative.

Changes to StatManager:
- StatType defined, mentioned before in changes to stat, this will allow us to track the stat more properly.

- ModifyStat changed to AddStatModifier.

Changes to StatModifier:
- Added modifierName, description, statType, statModifierType, source, and onExpire.


## 0.0.1

Initial project structure and implementation of the following systems:

### Core
---

#### Object Pool
- IPooledObject
- ObjectPool

#### State Machine
- IdleState
- State
- StateMachine
- Examples

### Gameplay
---

#### Attributes
- LevelSystem
- Stat
- StatManager
- StatModifier
- Examples

#### Hitbox
- Hitbox
- Examples

#### Resources
- Health
- Mana
- Stamina

### Utility
---
- AnimationCurveEvaluator
- DatatypeHelpers
- DontDestoryOnLoad
- SplineEvaluator
- Timer

