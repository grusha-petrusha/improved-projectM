using Godot;
using System;

public partial class Movement : Node2D
{
	int _speed = 2;

	public override void _Process(double delta)
	{
		if(Input.IsPhysicalKeyPressed(Key.A)) Position = new Vector2(Position.X-_speed, Position.Y);
		if (Input.IsPhysicalKeyPressed(Key.D)) Position = new Vector2(Position.X + _speed, Position.Y);
		if (Input.IsPhysicalKeyPressed(Key.W)) Position = new Vector2(Position.X, Position.Y - _speed);
		if (Input.IsPhysicalKeyPressed(Key.S)) Position = new Vector2(Position.X, Position.Y + _speed);

	}
}
