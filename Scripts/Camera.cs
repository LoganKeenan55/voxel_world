using Godot;
using System;

public partial class Camera : Camera3D
{
	[Export] private float Sensitivity = 0.2f;
	[Export] private float MoveSpeed = 20;

	[Export] private RayCast3D rayCast;
	[Export] private Terrain terrain;
	[Export] private MeshInstance3D terrainNode;

	private float voxelSize = .5f;
	private int brushRadius = 4; //(voxels)

	private float yaw = 0f;
	private float pitch = 0f;
	public override void _Ready()
	{   
		Input.MouseMode = Input.MouseModeEnum.Captured;
	}

	public override void _Process(double delta)
	{
		HandleMovement((float)delta);
		updateTerrain();

		if (Input.IsActionJustPressed("`"))
			GetTree().Quit(); 
	}

	private void HandleMovement(float delta)
	{
		Vector3 direction = Vector3.Zero;

		if (Input.IsActionPressed("w"))
			direction -= Transform.Basis.Z;
		if (Input.IsActionPressed("s"))
			direction += Transform.Basis.Z;

		if (Input.IsActionPressed("a"))
			direction -= Transform.Basis.X;
		if (Input.IsActionPressed("d"))
			direction += Transform.Basis.X;

		if (Input.IsActionPressed("space"))
			direction += Transform.Basis.Y;
		if (Input.IsActionPressed("ctrl"))
			direction -= Transform.Basis.Y;

		if (direction != Vector3.Zero)
			Position += direction.Normalized() * MoveSpeed * delta;

		if (Input.IsActionJustPressed("shift")) {
			MoveSpeed = MoveSpeed = 40;
		}
		if (Input.IsActionJustReleased("shift")) {
			MoveSpeed = MoveSpeed = 20;
		}
	}

	public override void _Input(InputEvent @event){
		if (@event is InputEventMouseMotion mouseMotion)
		{
			yaw -= mouseMotion.Relative.X * Sensitivity;
			pitch -= mouseMotion.Relative.Y * Sensitivity;

			pitch = Mathf.Clamp(pitch, -90f, 90f);

			RotationDegrees = new Vector3(pitch, yaw, 0f);
		}
	}

	public void updateTerrain(){
		bool dig = Input.IsActionPressed("leftClick");
		bool build = Input.IsActionPressed("rightClick");
		if (!dig && !build) return;
		rayCast.ForceRaycastUpdate();
		if (!rayCast.IsColliding()) return;

		Vector3 hitPos = rayCast.GetCollisionPoint();
		Vector3 normal = rayCast.GetCollisionNormal();

		hitPos = terrainNode.ToLocal(hitPos);
		normal = terrainNode.GlobalTransform.Basis.Inverse() * normal;

		Vector3 p = dig
			? hitPos - normal * (voxelSize * 0.5f)
			: hitPos + normal * (voxelSize * 0.5f);

		int x = Mathf.RoundToInt(p.X / voxelSize);
		int y = Mathf.RoundToInt(p.Y / voxelSize);
		int z = Mathf.RoundToInt(p.Z / voxelSize);

		terrain.setVoxelInRadius(x, y, z, brushRadius + , dig ? 0f : 1f);
	}
}
