# Madge V0.1 - Competitive Multiplayer Board Game

A Unity-based competitive multiplayer board and card game built on Unity's Netcode for GameObjects (NGO) framework.

## 🎮 Features

- **Multiplayer Support**: Built on Unity Netcode for GameObjects
- **Modular Board System**: 10x10 grid with 5x5 modular sections
- **Real-time Gameplay**: 5-minute competitive matches
- **Modern UI**: Built with Unity UI Toolkit
- **2.5D Top-down View**: Orthographic camera with customizable positioning

## 🛠️ Technical Stack

- **Unity**: 2022.3 LTS or newer
- **Netcode for GameObjects**: Multiplayer networking
- **UI Toolkit**: Modern UI system
- **Universal Render Pipeline (URP)**: Rendering pipeline
- **C#**: Programming language

## 🚀 Getting Started

### Prerequisites
- Unity 2022.3 LTS or newer
- Git

### Installation
1. Clone the repository:
   ```bash
   git clone https://github.com/dakota831/Madge-V0.1.git
   cd Madge-V0.1
   ```

2. Open the project in Unity Hub
3. Open the project in Unity Editor
4. Open the `MetagameScene` scene
5. Press Play to start

### Game Setup
1. Click "Offline" to start a single-player game
2. The game will automatically generate a 10x10 grid of tiles
3. Timer starts at 5 minutes
4. Click the "Win" button to end the match

## 📁 Project Structure

```
Assets/
├── Scripts/
│   ├── Runtime/
│   │   ├── Game/           # Game logic and components
│   │   ├── Metagame/       # Menu and lobby systems
│   │   └── Shared/         # Shared networking components
│   └── Editor/             # Editor scripts
├── Prefabs/                # Game object prefabs
├── UIToolkit/              # UI layouts and styles
└── Scenes/                 # Unity scenes
```

## 🎯 Game Mechanics

- **Board Generation**: Dynamic 10x10 grid with modular sections
- **Camera System**: Top-down orthographic view with customizable positioning
- **Timer System**: 5-minute competitive matches
- **Network Synchronization**: Real-time multiplayer support

## 🔧 Configuration

### Camera Settings
- Position: `(1.83, 12, 4.71)`
- Orthographic Size: `7.0`
- Rotation: `(90, 0, 0)` - Top-down view

### Timer Settings
- Match Duration: 5 minutes (300 seconds)
- Format: MM:SS display

## 🤝 Contributing

This is a personal project by Dakota. Feel free to fork and experiment!

## 📄 License

This project is for educational and personal use.

## 👨‍💻 Author

**Dakota** - [GitHub](https://github.com/dakota831)

---

*Built with Unity and lots of coffee ☕*
