using Godot;
using System.Collections.Generic;

public partial class FlockManager : Node2D
{
	[Export] public PackedScene BoidScene;
	[Export] public int BoidCount = 40;
	
	private List<Boid> boids = new List<Boid>();
	
	public override void _Ready()
	{
		SpawnBoids();
	}
	
	private void SpawnBoids()
	{
		if (BoidScene == null)
		{
			GD.PrintErr("BoidScene is NULL! Make sure to assign boid.tscn in the Inspector.");
			return;
		}
		
		// Define the actual playable area
		float worldWidth = 3840;
		float worldHeight = 2160;
		
		GD.Print($"Spawning {BoidCount} boids in {worldWidth}x{worldHeight} area");
		
		for (int i = 0; i < BoidCount; i++)
		{
			var boid = BoidScene.Instantiate<Boid>();
			
			// Spawn boids across the entire screen randomly
			boid.Position = new Vector2(
				(float)GD.RandRange(0, worldWidth),
				(float)GD.RandRange(0, worldHeight)
			);
			
			AddChild(boid);
			boids.Add(boid);
		}
		
		GD.Print($"Successfully spawned {boids.Count} boids!");
	}
	
	public override void _PhysicsProcess(double delta)
	{
		// Update flocking for each boid
		foreach (var boid in boids)
		{
			boid.Flock(boids);
		}
	}
}
