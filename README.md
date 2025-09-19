# 🍪 Cookie Clicker Demo (C# WinForms, Event-Driven)

A simple **Cookie Clicker demo game** built with **C# and Windows Forms**, using an **event-driven architecture** to separate game logic from the UI.

---

## 🎮 Features
- Click the **cookie button** to earn cookies.  
- Buy **Auto Clickers** that generate cookies every second.  
- **Reset Game** button to clear progress and start fresh.  
- **Event-driven design**:
  - `Game` class manages state (`Cookies`, `AutoClickers`).  
  - Events notify the UI whenever state changes.  
  - Decoupled game logic and UI.  

---

## 🛠️ Tech Stack
- **C# (.NET Framework / .NET 6+)**  
- **Windows Forms** for UI  
- **Event Source Mechanism** for state updates  

---

## 🚀 Getting Started

### Prerequisites
- [Visual Studio](https://visualstudio.microsoft.com/) (any edition that supports C# WinForms)  
- .NET Framework or .NET 6+  

### Run the App
1. Clone the repository:
   ```bash

   git clone https://github.com/BuketCulfaoglu/CookieClickerDemo.git
=======
   git clone https://github.com/yourusername/cookie-clicker-demo.git
2. Open the solution in Visual Studio.
3. Build and run the project.
4. Start clicking cookies 🍪

---

## 📖 Future Improvements

- Add more upgrades (factories, grandmas, etc.)
- Implement save/load functionality for progress persistence
- Add scaling costs and achievements
- Port to Blazor for a web version

