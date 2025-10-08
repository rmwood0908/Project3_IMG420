# Ryan Wood Project 3 - BOID SWARM

## Boid Flocking Game
A 2D space survival game template built in Godot that demonstrates Craig Reynolds' Boids flocking algorithm. Players must dodge a swarm of enemies that exhibit flocking behavior.

## Game Overview
**Objective:** Survive for 90 seconds while avoiding a flock of enemy boids that move using realistic flocking behaviors.

**Controls:**
- Arrow Keys: Move player
- The player loses health when colliding with boids
- Game ends when health reaches 0 or time runs out

## Flocking Algorithm Implementation
This project fully implements Craig Reynolds' Boids algorithm with all three core steering behaviors Seperation, Alignment, and Cohesion

### Emergent Gameplay
The flocking algorithm creates unpredictable patterns that make each playthrough unique. Unlike scripted enemy paths, boids react dynamically to each other, creating natural difficulty variation

### Visual Appeal & Intuitive Behavior
The constant swarm of boids make players naturally learn to avoid dense clusters and navigate through gaps without instruction.

### Technical Benefits
- **Scalability**: Adding more boids increases difficulty naturally without new AI programming
- **Performance**: Simple local rules (rather than complex pathfinding) keep the algorithm efficient even with 40+ entities
- **Dynamic Pacing**: The constant shifting between clustered and spread-out formations creates organic difficulty variation without manual difficulty curves

The three simple rules (separation, alignment, cohesion) working together create complex behavior that keeps the game challenging and engaging throughout the 90-second survival objective.

## How to Run
1. Clone the repository
2. Open the project in Godot
3. Press F5 or click the Play button
4. Use arrow keys to move and avoid the boids

## Next Steps
If this is the project that I expand upon in further assignments I would add features such as:
- A shooting system on the character to fight back against the swarm
- Being able to change the way the character is looking
- Add real sprites or animations to the boids and player character
- Make a you win or lose screen
- Make a homepage to lock into the game
- Add stages with more boids and different colors for background and enemy boids
- Change stage every 90 seconds


