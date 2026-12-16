using Godot;
using System;

namespace LogaNick.Scripts;

public partial class Player : CharacterBody3D
{
	[Export] private float GravityAcceleration = 9.8f; // Should not be less than MoveSpeed^2 / PlanetRadius
	[Export] private float Sensitivity = 0.2f;
	[Export] private float JumpVelocity = 7.5f;
	[Export] private float MoveSpeed = 10f; // Should not be greater than sqrt(GravityAcceleration * PlanetRadius)
	[Export] private Terrain terrain;

	/*OnReady*/ private Camera3D camera;
	/*OnReady*/ private Tool tool;
	/*OnReady*/ private Timer coyoteTimer;
	/*OnReady*/ private RayCast3D rayCast;
	/*OnReady*/ private MeshInstance3D terrainNode;
	/*OnReady*/ private World world;

	private bool wasOnFloor;

    public override void _Ready() {

		camera = GetNode<Camera3D>("Camera");
		tool = camera.GetNode<Tool>("Drill");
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
		HandleToolUse();
		HandleOtherInput();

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
		if (!IsOnFloor()) {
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

		if (Input.IsActionJustPressed("1")) {
			tool.SetVisible(false);
			tool = camera.GetNode<Tool>("Drill");
			tool.SetVisible(true);
		}
		if (Input.IsActionJustPressed("2")) {
			tool.SetVisible(false);
			tool = camera.GetNode<Weapon>("Pistol");
			tool.SetVisible(true);
		}
		if (Input.IsActionJustPressed("3")) {
			tool.SetVisible(false);
			tool = camera.GetNode<Weapon>("Shotgun");
			tool.SetVisible(true);
		}
		if (Input.IsActionJustPressed("4")) {
			tool.SetVisible(false);
			tool = camera.GetNode<Tool>("SuperDrill");
			tool.SetVisible(true);
		}
		if (Input.IsActionJustPressed("5")) {
			tool.SetVisible(false);
			tool = camera.GetNode<Weapon>("BirthdayCannon");
			tool.SetVisible(true);
		}
		if (Input.IsActionJustPressed("0")) {
			tool.SetVisible(false);
			tool = camera.GetNode<Tool>("DevTool");
			tool.SetVisible(true);
		}
	}
	
	private void HandleToolUse() {
		if(Input.IsActionPressed("leftClick")) {
			tool.Dig(terrain);
		}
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
