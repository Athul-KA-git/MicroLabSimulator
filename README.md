# 🧪 Titration Simulation (Unity)

A real-time interactive **acid-base titration simulation** built using Unity.
This project demonstrates a step-by-step laboratory workflow with UI-driven interactions, fluid visualization, and endpoint detection.

---

## 🎯 Overview

This simulation replicates the **standard titration procedure** in a guided and interactive format.
Users progress through each step while observing real-time changes in volume and solution color.

---

## 🚀 Features

* ✅ Step-based workflow system (enforced order)
* ✅ Interactive UI controls (buttons + slider)
* ✅ Burette filling simulation
* ✅ Initial reading capture
* ✅ Indicator addition with visual feedback
* ✅ Real-time titration using flow control
* ✅ Dynamic color transition at endpoint
* ✅ Result screen with calculated values
* ✅ Audio feedback (button clicks & fluid drip)
* ✅ Smooth camera transitions (focus views)

---

## 🧪 Workflow

The experiment follows a strict sequence:

1. **Start Experiment**
2. **Fill Burette**
3. **Set Initial Reading**
4. **Add Indicator**
5. **Titration (Adjust Flow Rate)**
6. **Endpoint Detection (Color Change)**
7. **Result Screen Display**

---

## 🎮 Controls

| Action              | Control |
| ------------------- | ------- |
| Fill Burette        | Button  |
| Set Initial Reading | Button  |
| Add Indicator       | Button  |
| Start Titration     | Button  |
| Adjust Flow         | Slider  |

---

## 📊 Result Calculation

* **Initial Reading**: Captured when user presses *Set Initial*
* **Final Reading**: Calculated after titration ends
* **Volume Used**:

  ```
  Used Volume = Initial Reading - Final Reading
  ```

---

## 🧠 Technical Implementation

### 🔹 Core Systems

* State-based workflow (`enum Step`)
* UI-driven interaction system
* Coroutine-based titration logic
* Material property animation (Color + Emission)
* Delayed result display system

### 🔹 Rendering & Visuals

* URP (Universal Render Pipeline)
* Skinned Mesh BlendShapes (fluid simulation)
* Material color interpolation for endpoint detection

### 🔹 UI

* Unity Canvas system
* TextMeshPro for text rendering

### 🔹 Audio

* Button click feedback
* Continuous fluid dripping sound during titration
* Result sound on completion

---

## 📂 Project Structure

```
Assets/
 ├── Scripts/
 │    └── GameManager.cs
 ├── Materials/
 ├── Prefabs/
 ├── Scenes/
 ├── UI/
 ├── SFX/
```

---

## ▶️ How to Run

### Option 1: Play Build

* Open `/Build` folder
* Run the executable

### Option 2: Unity Editor

* Open project in Unity
* Open main scene
* Click Play

---

## 🛠️ Tech Stack

* Unity (URP)
* C#
* TextMeshPro
* Shader Graph (optional materials)

---

## 💡 Key Highlights (For Reviewers)

* Clean and modular GameManager architecture
* Strict workflow enforcement (prevents skipping steps)
* Real-time visual feedback using material animation
* Performance-friendly implementation

---

## 👨‍💻 Author

**Athul KA**
Unity Developer | XR Developer

---

## ⭐ Future Improvements

* XR (VR) interaction support
* Advanced fluid shader simulation
* Interactive drag-based lab controls
* Multi-experiment support

---
