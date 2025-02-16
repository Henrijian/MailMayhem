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