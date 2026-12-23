using Godot;
using System;
using System.Numerics;

public partial class ViewmodelViewport : SubViewport
{

	private Godot.Vector2I screenSize;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready(){
		screenSize = GetWindow().Size;
		Size = screenSize;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
