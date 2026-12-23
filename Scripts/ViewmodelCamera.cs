using Godot;
using System;

public partial class ViewmodelCamera : Camera3D
{

	Camera3D mainCamera;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		mainCamera = GetParent().GetParent().GetParent().GetNode<Camera3D>("Camera");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		GlobalTransform = mainCamera.GlobalTransform;
	}
}
