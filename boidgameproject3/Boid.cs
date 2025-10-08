using Godot;
using System.Collections.Generic;

public partial class Boid : Area2D
{
	// Movement properties
	private Vector2 velocity;
	private Vector2 acceleration;
	
	// Tunable parameters
	[Export] public float MaxSpeed = 200.0f;
	[Export] public float MaxForce = 3.0f;
	[Export] public float PerceptionRadius = 50.0f;
	[Export] public float SeparationDistance = 25.0f;
	
	// Behavior weights
	[Export] public float SeparationWeight = 1.5f;
	[Export] public float AlignmentWeight = 1.0f;
	[Export] public float CohesionWeight = 1.0f;
	
	public override void _Ready()
	{
		// Add to boid group for collision detection
		AddToGroup("boid");
		
		// Random initial velocity
		float angle = (float)GD.RandRange(0, Mathf.Tau);
		velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * MaxSpeed;
	}
	
	public override void _PhysicsProcess(double delta)
	{
		// Update physics
		velocity += acceleration;
		velocity = velocity.LimitLength(MaxSpeed);
		Position += velocity * (float)delta;
		
		// Reset acceleration for next frame
		acceleration = Vector2.Zero;
		
		// Rotate sprite to face direction
		Rotation = velocity.Angle() + Mathf.Pi / 2; // +90° because triangle points up
		
		// Wrap around screen
		WrapAroundScreen();
	}
	
	public void Flock(List<Boid> boids)
	{
		Vector2 separation = Separate(boids);
		Vector2 alignment = Align(boids);
		Vector2 cohesion = Cohesion(boids);
		
		// Apply weights
		separation *= SeparationWeight;
		alignment *= AlignmentWeight;
		cohesion *= CohesionWeight;
		
		// Apply forces
		ApplyForce(separation);
		ApplyForce(alignment);
		ApplyForce(cohesion);
	}
	
	private Vector2 Separate(List<Boid> boids)
	{
		Vector2 steer = Vector2.Zero;
		int count = 0;
		
		foreach (var other in boids)
		{
			if (other == this) continue;
			
			float distance = Position.DistanceTo(other.Position);
			
			if (distance > 0 && distance < SeparationDistance)
			{
				Vector2 diff = (Position - other.Position).Normalized();
				diff /= distance; // Weight by distance
				steer += diff;
				count++;
			}
		}
		
		if (count > 0)
		{
			steer /= count;
			steer = steer.Normalized() * MaxSpeed;
			steer -= velocity;
			steer = steer.LimitLength(MaxForce);
		}
		
		return steer;
	}
	
	private Vector2 Align(List<Boid> boids)
	{
		Vector2 sum = Vector2.Zero;
		int count = 0;
		
		foreach (var other in boids)
		{
			if (other == this) continue;
			
			float distance = Position.DistanceTo(other.Position);
			
			if (distance > 0 && distance < PerceptionRadius)
			{
				sum += other.velocity;
				count++;
			}
		}
		
		if (count > 0)
		{
			sum /= count;
			sum = sum.Normalized() * MaxSpeed;
			Vector2 steer = sum - velocity;
			steer = steer.LimitLength(MaxForce);
			return steer;
		}
		
		return Vector2.Zero;
	}
	
	private Vector2 Cohesion(List<Boid> boids)
	{
		Vector2 sum = Vector2.Zero;
		int count = 0;
		
		foreach (var other in boids)
		{
			if (other == this) continue;
			
			float distance = Position.DistanceTo(other.Position);
			
			if (distance > 0 && distance < PerceptionRadius)
			{
				sum += other.Position;
				count++;
			}
		}
		
		if (count > 0)
		{
			sum /= count;
			return Seek(sum);
		}
		
		return Vector2.Zero;
	}
	
	private Vector2 Seek(Vector2 target)
	{
		Vector2 desired = (target - Position).Normalized() * MaxSpeed;
		Vector2 steer = desired - velocity;
		return steer.LimitLength(MaxForce);
	}
	
	private void ApplyForce(Vector2 force)
	{
		acceleration += force;
	}
	
	private void WrapAroundScreen()
	{
		var screenSize = GetViewportRect().Size;
		
		if (Position.X < -20) Position = new Vector2(screenSize.X + 20, Position.Y);
		if (Position.X > screenSize.X + 20) Position = new Vector2(-20, Position.Y);
		if (Position.Y < -20) Position = new Vector2(Position.X, screenSize.Y + 20);
		if (Position.Y > screenSize.Y + 20) Position = new Vector2(Position.X, -20);
	}
	
	public Vector2 GetVelocity() => velocity;
}
