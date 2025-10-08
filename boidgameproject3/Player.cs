using Godot;

public partial class Player : Area2D
{
	[Export] public float Speed = 400.0f;
	
	private int health = 100;
	private bool isInvulnerable = false;
	
	public override void _Ready()
	{
		// Connect collision signal
		AreaEntered += OnAreaEntered;
	}
	
	public override void _PhysicsProcess(double delta)
	{
		// Get input
		Vector2 velocity = Vector2.Zero;
		
		if (Input.IsActionPressed("ui_right"))
			velocity.X += 1;
		if (Input.IsActionPressed("ui_left"))
			velocity.X -= 1;
		if (Input.IsActionPressed("ui_down"))
			velocity.Y += 1;
		if (Input.IsActionPressed("ui_up"))
			velocity.Y -= 1;
		
		// Normalize and move
		if (velocity.Length() > 0)
		{
			velocity = velocity.Normalized() * Speed;
		}
		
		Position += velocity * (float)delta;
		
		// Keep player on screen
		var screenSize = GetViewportRect().Size;
		Position = new Vector2(
			Mathf.Clamp(Position.X, 0, screenSize.X),
			Mathf.Clamp(Position.Y, 0, screenSize.Y)
		);
	}
	
	private void OnAreaEntered(Area2D area)
	{
		if (area.IsInGroup("boid") && !isInvulnerable)
		{
			TakeDamage(10);
			
			// Brief invulnerability
			isInvulnerable = true;
			GetTree().CreateTimer(0.5).Timeout += () => isInvulnerable = false;
		}
	}
	
	private void TakeDamage(int damage)
	{
		health -= damage;
		GD.Print($"Health: {health}");
		
		if (health <= 0)
		{
			GameOver();
		}
	}
	
	private void GameOver()
	{
		GD.Print("Game Over!");
		GetTree().ReloadCurrentScene();
	}
	
	public int GetHealth() => health;
}
