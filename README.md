# Adventure Capitalist – Developer Test Panel Unlock

![Preview](Preview.jpg)

## Overview
This project is a **BepInEx mod** for *Adventure Capitalist* that exposes a **hidden developer test panel** already present in the game’s codebase.

The mod enables the UI whenever entering a planet.

---

## Technical Details
- **Game Architecture:** 32-bit (x86)
- **Mod Loader:** BepInEx **x86**
- **Target Framework:** .NET Framework **4.8.x**
- **Game Engine:** Unity (Mono)

> ⚠️ Adventure Capitalist is **32-bit only**, so the 64-bit version of BepInEx will **not** work.

---

## What This Mod Does
- Reveals a **developer-only test/debug panel** hidden in the game
- Hooks into existing game logic (no custom cheat logic written)
- Allows inspection and interaction with internal systems exposed by the panel

This project is primarily for **educational and exploratory purposes**, such as:
- Learning Unity reverse engineering
- Understanding how debug tooling is shipped but disabled
- Practicing modding with BepInEx and Harmony

---

## Disclaimer
This project is **not affiliated with or endorsed by Hyper Hippo Games**.  
Use at your own discretion.
- This mod does **not** bypass purchases or DRM
- The functionality enabled is already tracked internally by the game
- Intended for experimentation, learning, and curiosity

## Installation
1. Install **BepInEx x86** for Unity Mono
2. Place the compiled `.dll` into plugins folder
3. Launch the game

👉 **[Download Latest Release](DevModalAccess.dll)**