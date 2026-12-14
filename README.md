# 🚦 Traffic Light Control

A reusable Windows Forms UserControl built with C# that simulates a traffic light system with automatic state transitions, configurable durations, countdown display, and custom events.

## 📌 Overview

**Traffic Light Control** is a custom Windows Forms component designed to simulate a traffic light system.

It manages three traffic light states (Red, Orange, and Green), automatically transitions between them using a Timer, and displays the remaining time for each state.

The control provides configurable properties, public methods, and custom events, allowing developers to integrate and manage the traffic light simulation within other Windows Forms applications.

## ✨ Features

- **Reusable UserControl:** A custom component that can be integrated into multiple Windows Forms applications.
- **Three Traffic Light States:** Red, Orange, and Green.
- **Automatic State Transitions:** Manages the traffic light sequence automatically.
- **Countdown Display:** Displays the remaining time for the current light.
- **Configurable Durations:** Customize the duration of each light.
- **Custom Events:** Notifies external applications when a light is turned on or off.
- **Start and Stop Methods:** Control the simulation programmatically.
- **Visual Feedback:** Updates light images and countdown text colors according to the current state.
- **Event Arguments:** Provides information about the light state and its duration through a custom event arguments class.

## 🔄 Traffic Light Sequence

The control follows this repeating sequence:

```text
Red → Orange → Green → Orange → Red
```

The Orange light acts as a transition state between Red and Green.

## 🛠️ Technologies Used

- C#
- .NET Windows Forms
- Windows Forms UserControl
- Timer Component
- Object-Oriented Programming (OOP)
- Properties and Enumerations
- Events and Event Handling

## ⚙️ Properties

| Property | Description | Default Value |
|---|---|---|
| `CurrentLight` | Gets or sets the current traffic light state. | Red |
| `RedTime` | Defines the Red light duration. | 10 seconds |
| `OrangeTime` | Defines the Orange light duration. | 3 seconds |
| `GreenTime` | Defines the Green light duration. | 10 seconds |

## 📢 Custom Events

The control provides six events to monitor traffic light state changes.

| Event | Description |
|---|---|
| `RedLightOn` | Triggered when the Red light is activated. |
| `RedLightOff` | Triggered when the Red light is deactivated. |
| `OrangeLightOn` | Triggered when the Orange light is activated. |
| `OrangeLightOff` | Triggered when the Orange light is deactivated. |
| `GreenLightOn` | Triggered when the Green light is activated. |
| `GreenLightOff` | Triggered when the Green light is deactivated. |

### Event Arguments

The custom `TraficLightEventArgs` class provides two properties:

- `CurrentLight`: Identifies the light associated with the event.
- `LightDuration`: Provides the duration associated with that light.

## 🚀 Usage

After adding the custom control to your Windows Forms project, you can manage the simulation through its public methods and properties.

### 1. Start the Simulation

```csharp
ctrlTraficLight1.Start();
```

### 2. Stop the Simulation

```csharp
ctrlTraficLight1.Stop();
```

### 3. Configure Light Durations

```csharp
ctrlTraficLight1.RedTime = 15;
ctrlTraficLight1.OrangeTime = 3;
ctrlTraficLight1.GreenTime = 12;
```

### 4. Get the Current Light Duration

```csharp
int duration = ctrlTraficLight1.GetCurrentTime();
```

### 5. Subscribe to Custom Events

```csharp
ctrlTraficLight1.RedLightOn += (sender, e) =>
{
    MessageBox.Show(
        $"Red Light is ON for {e.LightDuration} seconds");
};

ctrlTraficLight1.GreenLightOff += (sender, e) =>
{
    MessageBox.Show(
        $"{e.CurrentLight} light is OFF");
};
```

## 🎯 Learning Objectives

This project demonstrates practical implementation of:

- Creating reusable Windows Forms UserControls.
- Applying Object-Oriented Programming principles.
- Encapsulation and property management.
- Working with Enumerations.
- Implementing custom events and event arguments.
- Managing time-based operations using Timer.
- Designing automatic state transition logic.
- Building reusable and configurable UI components.

## 📄 License

This project is intended for educational and learning purposes.