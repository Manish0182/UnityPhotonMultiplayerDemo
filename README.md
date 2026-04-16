# 🎮 Unity Photon Multiplayer Shooter Demo

A real-time multiplayer shooter built using Unity and Photon PUN 2.
This project demonstrates core multiplayer concepts including player synchronization, shooting mechanics, health system, scoring, and mobile controls.

---

## 🚀 Features

* 🔌 Photon PUN 2 multiplayer integration
* 👥 Real-time player synchronization
* 🎮 Player movement (PC + Mobile joystick support)
* 🔫 Shooting system with hit detection (RPC-based)
* ❤️ Health system with synced UI
* 🏆 Hit-based scoring system
* 🧠 Ownership-based collision handling (no double damage)
* 🔄 Reconnection support (Reconnect & Rejoin)
* ❌ Game Over / ✅ Level Complete system
* 📱 Mobile-friendly controls (joystick + touch input separation)

---

## 🛠 Tech Stack

* Unity (2021+ / 2022+ LTS recommended)
* Photon PUN 2
* C#

---

## 🎮 Gameplay Overview

* Two players join a room
* Players spawn at opposite sides
* Move using keyboard (PC) or joystick (mobile)
* Shoot bullets to damage opponent
* Score increases on every successful hit
* Game ends when one player’s health reaches zero

---

## 📸 Screenshots

<img width="399" height="892" alt="image" src="https://github.com/user-attachments/assets/97393eb8-80c9-4216-b454-2f113a3fbcfc" />

<img width="405" height="900" alt="image" src="https://github.com/user-attachments/assets/2e2f58a4-fdad-4f09-bf62-47a448f9dbf0" />

<img width="410" height="899" alt="image" src="https://github.com/user-attachments/assets/41578d26-97d7-4aff-904e-c45ed532fe29" />

<img width="412" height="900" alt="image" src="https://github.com/user-attachments/assets/e2ca04ff-2219-413a-8c21-f2f4fc483754" />

<img width="404" height="885" alt="image" src="https://github.com/user-attachments/assets/610bed35-04d8-4f3e-8c99-99d577cde2e7" />

<img width="410" height="902" alt="image" src="https://github.com/user-attachments/assets/58088919-f9c2-4c1f-98f1-9a6505fccd88" />

---

## ▶️ How to Run

1. Clone the repository
2. Open project in Unity
3. Go to:

   ```
   Photon → PUN Wizard
   ```
4. Add your **Photon App ID**
5. Open the main scene
6. Run two instances (Editor + Build)

---

## ⚠️ Important Note

* This project requires a **Photon App ID** to run
* You can create one for free from Photon Dashboard

---

## 📁 Project Structure

```
Assets/
 ├── Scripts/
 │    ├── GamePlay/
 │    ├── Manager/
 │    ├── Controller/
 ├── Prefabs/
 ├── _Scenes/
```

---

## 💡 Key Learnings

This project demonstrates:

* Multiplayer architecture using Photon
* RPC communication and synchronization
* Ownership handling (`photonView.IsMine`)
* Handling duplicate events in networked physics
* Mobile + PC input handling
* Basic matchmaking and room system

---

## 🚀 Future Improvements

* 🔊 Sound effects
* 🎯 Aim system / crosshair
* 🧍 Player name display
* 🏁 Matchmaking UI improvements
* 🌐 Dedicated server architecture (Fusion upgrade)

---

## 👨‍💻 Author

Manish Ghoghari

---

## ⭐ If you like this project

Give it a ⭐ on GitHub and feel free to connect!

---
