using Godot;
using System;

public partial class Player : CharacterBody3D
{

	public const float JumpVelocity = 4.5f;

	[Export] private float Sensitivity = 0.2f;
	[Export] private float MoveSpeed = 20f;


	[Export] private Terrain terrain;
	/*OnReady*/ private Camera3D camera;
	/*OnReady*/ private RayCast3D rayCast;
	/*OnReady*/ private MeshInstance3D terrainNode;

	private float voxelSize = .5f;
	private int brushRadius = 4; // (voxels)

    public override void _Ready() {
        base._Ready();

		camera = GetNode<Camera3D>("Camera");
		rayCast = GetNode<RayCast3D>("Camera/RayCast3D");

		terrainNode = terrain.GetNode<MeshInstance3D>("MeshInstance3D");

		Input.MouseMode = Input.MouseModeEnum.Captured;

		
    }


	public override void _PhysicsProcess(double delta) {
		

		HandleMovement((float)delta);
		UpdateTerrain();

		if (Input.IsActionJustPressed("`"))
			GetTree().Quit(); 

		

	}

	private void HandleMovement(float delta) {
		Vector3 velocity = Velocity;

		// Add the gravity.
		if (!IsOnFloor()) {
			// velocity += GetGravity() * (float)delta;
		}

		// Handle Jump.
		if (Input.IsActionJustPressed("ui_accept") /*&& IsOnFloor()*/) {
			velocity.Y = JumpVelocity;
		}

		// Get the input direction and handle the movement/deceleration.
		// As good practice, you should replace UI actions with custom gameplay actions.
		Vector2 inputDir = Input.GetVector("a", "d", "w", "s");
		Vector3 direction = (Transform.Basis * new Vector3(inputDir.X, 0, inputDir.Y)).Normalized();
		if (direction != Vector3.Zero) {
			velocity.X = direction.X * MoveSpeed;
			velocity.Z = direction.Z * MoveSpeed;
		} 
		else {
			velocity.X = Mathf.MoveToward(Velocity.X, 0, MoveSpeed);
			velocity.Z = Mathf.MoveToward(Velocity.Z, 0, MoveSpeed);
		}
		
		Velocity = velocity;
		MoveAndSlide();
	}

	public override void _Input(InputEvent @event) {
		if (@event is InputEventMouseMotion mouseMotion) {	
			float yaw = RotationDegrees.Y - mouseMotion.Relative.X * Sensitivity;
			float pitch = camera.RotationDegrees.X - mouseMotion.Relative.Y * Sensitivity;

			pitch = Mathf.Clamp(pitch, -90f, 90f);

			RotationDegrees = new Vector3(RotationDegrees.X, yaw, RotationDegrees.Z);
			camera.RotationDegrees = new Vector3(pitch, camera.RotationDegrees.Y, camera.RotationDegrees.Z);

			RotationDegrees = new Vector3(pitch, yaw, 0f);
		}
	}

	public void UpdateTerrain() {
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

		terrain.setVoxelInRadius(x, y, z, brushRadius, dig ? 0f : 1f);
	}
}
