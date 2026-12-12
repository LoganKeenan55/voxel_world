using Godot;
using System;

namespace LogaNick.Scripts;

public partial class Player : CharacterBody3D
{
	[Export] private float GravityAcceleration = 9.8f; // Should not be less than MoveSpeed^2 / PlanetRadius
	[Export] private float Sensitivity = 0.2f;
	[Export] private float JumpVelocity = 4.5f;
	[Export] private float MoveSpeed = 10f; // Should not be greater than sqrt(GravityAcceleration * PlanetRadius)
	[Export] private Terrain terrain;

	/*OnReady*/ private Camera3D camera;
	/*OnReady*/ private Timer coyoteTimer;
	/*OnReady*/ private RayCast3D rayCast;
	/*OnReady*/ private MeshInstance3D terrainNode;
	/*OnReady*/ private World world;

	private float voxelSize = .5f;
	private int brushRadius = 4; // (voxels)
	private bool wasOnFloor;

    public override void _Ready() {

		camera = GetNode<Camera3D>("Camera");
		rayCast = GetNode<RayCast3D>("Camera/RayCast3D");
		coyoteTimer = GetNode<Timer>("CoyoteTimer");
		world = GetParent<World>();

		terrainNode = terrain.GetNode<MeshInstance3D>("MeshInstance3D");

		Input.SetMouseMode(Input.MouseModeEnum.Captured);

		wasOnFloor = IsOnFloor();
		
    }

	public override void _PhysicsProcess(double delta) {
		
		HandleOrientation();
		HandleGroundedState();
		HandleGravity((float) delta);
		HandleMovement((float) delta);
		HandleOtherInput();
		UpdateTerrain();

	}

	private void HandleOrientation() {
		Quaternion newQuat = new Quaternion(GetTransform().Basis.Y, -GetDownDirection());
		OrientPlayer(newQuat);
		
		SetUpDirection(-GetDownDirection());
	}

	private void HandleGroundedState() {
		if (!IsOnFloor() && wasOnFloor) {
			coyoteTimer.Start();
		}
		wasOnFloor = IsOnFloor();
	}

	private void HandleGravity(float delta) {
		if (!IsGrounded()) {
			SetVelocity(GetVelocity() + GetDownDirection() * GravityAcceleration * delta);
		}
	}

	private void HandleMovement(float delta) {
		Vector3 velocity = GetVelocity();
		Vector3 gravityVelocity = velocity.Project(GetDownDirection());
		Vector2 inputDir = Input.GetVector("a", "d", "w", "s").Normalized();
		
        if (!inputDir.Equals(Vector2.Zero)) {
			Vector3 movementVelocity = new Vector3();

			movementVelocity += GetGlobalBasis().X * inputDir.X * MoveSpeed;
			movementVelocity += GetGlobalBasis().Z * inputDir.Y * MoveSpeed;

			velocity = movementVelocity + gravityVelocity;
		} 
		else {
			velocity.X = Mathf.MoveToward(GetVelocity().X, gravityVelocity.X, MoveSpeed * delta * 60);
			velocity.Y = Mathf.MoveToward(GetVelocity().Y, gravityVelocity.Y, MoveSpeed * delta * 60);
			velocity.Z = Mathf.MoveToward(GetVelocity().Z, gravityVelocity.Z, MoveSpeed * delta * 60);
		}

		if (Input.IsActionJustPressed("ui_accept") && IsGrounded()) {
			Vector3 movementVelocity = velocity - gravityVelocity;
			velocity = movementVelocity - GetDownDirection() * JumpVelocity;
		}

		SetVelocity(velocity);
		MoveAndSlide();
	}

	private void HandleOtherInput() {
		if (Input.IsActionJustPressed("ui_cancel")) {
			Input.SetMouseMode(Input.MouseModeEnum.Visible);
		}

		if (Input.IsActionJustPressed("`")) {
			GetTree().Quit(); 
		}

	}

	private void UpdateTerrain() {
		bool dig = Input.IsActionPressed("leftClick");
		bool build = Input.IsActionPressed("rightClick");
		if (!dig && !build) return;
		rayCast.ForceRaycastUpdate();
		if (!rayCast.IsColliding()) return;

		Vector3 hitPos = rayCast.GetCollisionPoint();
		Vector3 normal = rayCast.GetCollisionNormal();

		hitPos = terrainNode.ToLocal(hitPos);
		normal = terrainNode.GetGlobalTransform().Basis.Inverse() * normal;

		Vector3 p = dig
			? hitPos - normal * (voxelSize * 0.5f)
			: hitPos + normal * (voxelSize * 0.5f);

		int x = Mathf.RoundToInt(p.X / voxelSize);
		int y = Mathf.RoundToInt(p.Y / voxelSize);
		int z = Mathf.RoundToInt(p.Z / voxelSize);

		terrain.SetVoxelInRadius(x, y, z, brushRadius, dig ? 0 : 1);
	}

	private void HandleMouseMovement(InputEventMouseMotion mouseMotion) {
		float localPitch = camera.GetRotationDegrees().X - mouseMotion.GetRelative().Y * Sensitivity;
		float localYawDiff = mouseMotion.GetRelative().X * Sensitivity;
		
		localPitch = Mathf.Clamp(localPitch, -90f, 90f);
		camera.SetRotationDegrees(new Vector3(localPitch, camera.GetRotationDegrees().Y, camera.GetRotationDegrees().Z));
		
		Quaternion newQuat = new Quaternion(GetDownDirection(), Mathf.DegToRad(localYawDiff));
		OrientPlayer(newQuat);
	}
	
	public override void _Input(InputEvent @event) {
		if (@event is InputEventMouseMotion mouseMotion) {
			HandleMouseMovement(mouseMotion);
		}
	}

	private void OrientPlayer(Quaternion newQuat) {
		Transform3D transform = GetTransform();
		Quaternion currentQuat = new Quaternion(transform.Basis.Orthonormalized());
		Vector3 currentScale = transform.Basis.Scale;

		transform.Basis = new Basis(newQuat * currentQuat).Scaled(currentScale);
		SetTransform(transform);
	}

	private bool IsGrounded() {
		return IsOnFloor() || coyoteTimer.GetTimeLeft() > 0;
	}

	private Vector3 GetDownDirection() {
		return (world.GetPlanetCenter() - GetGlobalPosition()).Normalized();
	}
}
