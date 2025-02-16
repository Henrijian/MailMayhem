# Overview

Step into the shoes of a dedicated postman determined to deliver every piece of mail on time! Each level challenges you with a ticking clock—fail to deliver all letters before time’s up, and you’ll be “fired.” To succeed, plot the most efficient route and race against the clock.

Along the way, beware of unexpected hazards. Guard dogs lurk in some yards, and if they catch you, you’ll be dazed for a moment, costing precious seconds. Watch out for other obstacles as well, such as speeding cars, tricky road bumps, and slippery banana peels. Each obstacle triggers different setbacks: you might be launched skyward, forced off your bike, or veer off course entirely.

Your ultimate goal? Deliver every letter in record time and conquer all levels to become the king of postmen!

# Formal elements

## Player & Interaction Mode

- Single player

## **Objectives**

- **Primary Objective:** Deliver all mail to the correct locations within the time limit.
- **Secondary Objectives:**
    - Minimize travel time by finding the most efficient route.
    - Avoid obstacles and penalties to maintain speed and reduce time loss.

## **Procedures**

- **Starting Action:**
    - Main menu
- **Progression of Action:**
    - **Movement/Navigation:**
        - Control the postman’s bike (or on foot) around the map.
        - Steer, accelerate, brake, or make detours to reach each delivery point.
    - **Delivery:**
        - Stop or slow down at each house to deliver mail.
        - Confirm mail delivery (could be via a button press, entering a “delivery zone,” etc.).
- **Special Actions:**
    - None
- **Resolving Actions:**
    - After successfully delivering all mail in a level, proceed to the next level with increased difficulty (more deliveries, trickier map layouts, more obstacles, etc.).

## **Rules**

- **Rules Defining Objects/Concepts:**
    - All mail items designated for that level must be delivered to the correct addresses to succeed.
- **Rules Restricting Actions:**
    - **Time Limit:**
        - Each level has a strict timer. Failure to deliver all mail within this limit results in losing the level (“getting fired”).
    - **Physical Boundaries.**
- **Rule Determining Effects:**
    - Dogs: Getting caught triggers a short stun/dizzy penalty.
    - Road Hazards (cars, bumps, banana peels): Cause various setbacks like being knocked off course, slowed down, or losing control briefly.

## **Characters**

- **Player (The Postman):**
    - The main character tasked with delivering mail under time pressure.
- **Dogs:**
    - Threats guarding certain properties. They inflict a stun penalty when they catch the player.
- **Non-Player Entities (Optional/Contextual):**
    - Neighborhood residents (not necessarily interactive, but could react to the player or obstacles).
    - Cars or other moving obstacles that can impede the player’s path.

## **Resources**

- **Time:**
    - The most critical resource; every second counts.
- **Mail Items:**
    - Quantity of letters or packages to deliver (conceptually also a “checklist” of tasks).
- **Player Health/Stamina (Optional):**
    - Depending on design, you could incorporate a health bar or stamina to limit how many collisions or dog encounters are survivable.
- **Power-Ups (Optional):**
    - You might introduce power-ups that give speed boosts, temporary dog deterrents, or extra time.

## **Conflicts**

- **Obstacles:**
    - Large buildings - aquarium, stadium, statues, you need to spend time to avoid them by going around them.
- **Opponents:**
    - Dogs, cars, road bumps, banana peels—each can slow progress or create detours.
- **Dilemmas:**
    - Balancing the fastest path with potential unexpected obstacles.

## **Boundaries**

- **Level Map:**
    - Each level has a defined geographic boundary (streets, yards, and properties). The player cannot move outside this boundary.
- **Roads & Yards:**
    - Certain areas may be “off-limits” except through specific openings (e.g., fences with gates).
- **Game World Rules:**
    - The physics or collision boundaries that dictate how and where the player can travel.

## **Outcome**

- **Win Condition:**
    - Successfully deliver all mail within the time limit. Advance to the next level.
    - Completing all levels crowns the player as the “King of Postmen.”
- **Fail Condition:**
    - Failing to deliver all mail before time runs out results in losing the level (“getting fired”).
    - Excessive obstacle penalties might also lead to a fail state if they cause too much time loss.

# Style Guide

To ensure smooth collaboration on this project, please adhere to the style guide provided at the link below: https://google.github.io/styleguide/csharp-style.html

# System Architecture

**1. Game Manager / Core Loop**

- **File:** `Scripts/Core/GameManager.cs`
- **Responsibilities:**
    - Manage game states (MainMenu, InGame, Pause, GameOver).
    - Handle level transitions and overall timing.

---

**2. Player Controller**

- **Files:** `Scripts/Player/PlayerController.cs`, `Scripts/Player/PlayerAnimation.cs`
- **Responsibilities:**
    - Process input and control movement (bike/foot).
    - Trigger animations based on actions (idle, delivering).

---

**3. Level Manager**

- **File:** `Scripts/Level/LevelManager.cs`
- **Responsibilities:**
    - Load level layouts, boundaries, and delivery zones.
    - Manage dynamic difficulty adjustments.

---

**4. Delivery System**

- **File:** `Scripts/Level/DeliveryZone.cs`
- **Responsibilities:**
    - Detect mail delivery via trigger zones.
    - Update scoring based on delivery performance.

---

**5. Obstacle Manager**

- **Files:** `Scripts/Obstacles/ObstacleManager.cs`, `Scripts/Obstacles/DogAI.cs`
- **Responsibilities:**
    - Spawn and control hazards (dogs, cars, etc.).
    - Apply penalties on collision (e.g., stun effect).

---

**6. UI Manager**

- **File:** `Scripts/UI/UIManager.cs`
- **Responsibilities:**
    - Update in-game HUD (timer, score, delivery count).
    - Manage main menu interactions.

---

**7. Audio Manager**

- **File:** `Scripts/Audio/AudioManager.cs`
- **Responsibilities:**
    - Play background music and sound effects.
    - Synchronize audio with game events (delivery, collision).

---

**8. Integration with Unity’s Built-In Systems**

- **Physics & Collision:**
    
    Use Unity’s built-in physics engine to handle collision detection. Attach appropriate colliders (BoxCollider, SphereCollider, etc.) to your prefabs.
    
- **Animation:**
    
    Use the Animator Controller (located in the `Animations/` folder) to control player and obstacle animations. Configure transitions and parameters based on game state (e.g., "isDelivering", "isStunned").
    
- **Input:**
    
    Unity’s Input System is utilized in `PlayerController.cs` for processing movement and action triggers.

# **Implementation Flow**

1. **Scene Initialization:**
    - The **MainMenu** scene (in `Scenes/MainMenu.unity`) loads.
    - Upon starting the game, `GameManager.cs` initializes and loads the first level via `LevelManager.cs`.
2. **Gameplay Loop:**
    - **`PlayerController.cs`** captures input and updates the player’s movement.
    - When the player enters a delivery zone (trigger detected in `DeliveryZone.cs`), the delivery system confirms the action and updates the score.
    - **`ObstacleManager.cs`** (and its components like `DogAI.cs`) handle dynamic hazards and trigger penalties on collision.
3. **UI & Audio:**
    - **`UIManager.cs`** continuously updates the timer and score on the HUD.
    - **`AudioManager.cs`** plays sounds tied to specific actions (e.g., delivery confirmations, collisions).
4. **Level Transition & Game Over:**
    - `GameManager.cs` monitors the countdown timer.
    - When time runs out or all deliveries are made, `GameManager.cs` transitions the game state, either ending the level or moving on to a more challenging one.