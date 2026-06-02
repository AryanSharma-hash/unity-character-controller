# 🚀 Advanced Unity 3D Character Controller

A lightweight, robust, and highly modular **C# Character Controller** built specifically for Unity game development. This script handles fluid 3D movement mechanics, smooth camera orientation alignment, and physics interactions out of the box.

---

## 🛠️ Key Features

* **Smooth Movement Translation:** Built-in calculation for responsive accelerating and decelerating movement profiles.
* **Camera-Relative Controls:** Player movement automatically aligns to the direction your main camera is facing.
* **Inspector-Friendly:** All primary variables (Speed, Jump Force, Gravity modifiers) are completely exposed as serialized fields for effortless tuning.
* **Clean & Extensible:** Written following industry-standard C# conventions, making it easy to adapt for custom state machines or animation rigging.

---

## 📦 Installation & Setup

Getting this running in your Unity project takes less than a minute:

1. **Import the Script:** Download the `charactercontroller.cs` file and drop it anywhere into your Unity project's `Assets/Scripts` folder.
2. **Prepare the Player GameObject:** 
   * Create a 3D Capsule or model in your hierarchy to act as your Player.
   * Add a native **Character Controller** component to it via the Inspector window.
3. **Attach the Component:** Drag and drop the `charactercontroller.cs` script directly onto your Player object.
4. **Configure Components:** If your script requires references (like the Camera or an Animator), simply drag those respective GameObjects into the empty slots on the script component in the Inspector.
5. **Press Play!** Use standard keyboard input (`WASD` or Arrow keys) to test your movement.

---

## ⚙️ Customization Guide

You can easily adjust the physics feel directly inside the Unity Inspector without changing the underlying code:

| Parameter | Type | Default Value | Description |
| :--- | :--- | :--- | :--- |
| `moveSpeed` | float | `6.0` | Controls the default walking pace of the actor. |
| `gravity` | float | `9.81` | Downward force applied per-frame when not grounded. |
| `rotationSpeed` | float | `15.0` | Interpolation speed for the character snapping to face movement direction. |

---

## 📄 License

This project is licensed under the **MIT License** — meaning you are fully free to modify, distribute, and use this script in both free and commercial video games!
