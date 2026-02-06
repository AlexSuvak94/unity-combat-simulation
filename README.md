# Tick-Based Combat Simulation Prototype

## Overview

This project is a small deterministic, tick-based combat simulation written in pure C#. It demonstrates core multiplayer networking concepts such as fixed-tick simulation, input buffering, ability execution, and rollback-ready state management.

The simulation is engine-agnostic and does not depend on Unity or any rendering framework. It is designed so the logic could run on a server or be visualized by an external engine.

The goal of this prototype is to establish a foundation for client prediction, server validation, and rollback reconciliation workflows.

---

## Core Concepts Demonstrated

### Tick-Based Simulation

The world updates in discrete ticks at a fixed rate. Every tick:

- Inputs are applied
- Player abilities are processed
- Positions and cooldowns are updated

This ensures predictable and repeatable simulation behavior.

---

### Deterministic Logic

The simulation is structured so that:

- Identical input sequences produce identical outcomes
- State evolves strictly per tick

This is essential for replay systems and rollback networking.

---

### Input Buffering

Inputs are stored per tick and applied during simulation updates. This enables:

- Replay of past inputs
- State reconstruction
- Rollback preparation

---

### Player Abilities

Two example abilities are implemented:

**Dash**

- Tick-based movement burst
- Limited duration
- Cooldown enforcement

**Melee**

- Instant attack state
- Tick-based cooldown handling

All ability logic runs inside the deterministic simulation.

---

### State Snapshot Foundation

The simulation supports cloning game state. This is required for:

- Rollback networking
- Server reconciliation
- Replay debugging

---

## Project Structure

```
CombatSimulation
│
├── Program.cs
│   Console entry point for simulation demo
│
└── Simulation/
    ├── InputCommand.cs
    ├── Player.cs
    ├── GameState.cs
    └── TickManager.cs
```

### Responsibilities

**Program.cs**

- Creates the simulation
- Feeds example inputs
- Outputs tick results

**Simulation Folder**

Contains all deterministic gameplay logic:

- Player state and abilities
- Tick processing
- Input buffering
- Snapshot support

This code is engine-independent.

---

## How to Run

### Requirements

- .NET 7 or newer
- Visual Studio or compatible IDE

### Steps

1. Open the project in Visual Studio
2. Build the solution
3. Press Run

The console will display tick-by-tick simulation output.

---

## Design Goals

This prototype prioritizes:

- Deterministic simulation behavior
- Clean separation of logic and visualization
- Rollback-friendly architecture
- Readability and extensibility

---

## Future Extensions

Possible next steps include:

- Client prediction simulation
- Server authority validation
- Rollback reconciliation
- Network latency simulation
- Unity visualization layer
- Multi-player synchronization

---

## Purpose

This project demonstrates networking-ready gameplay architecture principles used in real-time multiplayer systems.