using Godot;

public partial class GameManager : Node2D
{
	private Label timeLabel;
	private Label scoreLabel;
	private Player player;
	
	private float gameTime = 60.0f;
	
	public override void _Ready()
	{
		timeLabel = GetNode<Label>("UI/timeLabel");
		scoreLabel = GetNode<Label>("UI/scoreLabel");
		player = GetNode<Player>("Player");
	}
	
	public override void _Process(double delta)
	{
		// Update timer
		gameTime -= (float)delta;
		timeLabel.Text = $"Time: {Mathf.CeilToInt(gameTime)}";
		
		// Update health display
		scoreLabel.Text = $"Health: {player.GetHealth()}";
		
		// Win condition
		if (gameTime <= 0)
		{
			GD.Print("You Win!");
			GetTree().ReloadCurrentScene();
		}
	}
}
