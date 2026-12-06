using Godot;
using System;

namespace LogaNick.Scripts;

public partial class Player : CharacterBody3D
{

	public const float JumpVelocity = 4.5f;

	[Export] private float Sensitivity = 0.2f;
	[Export] private float MoveSpeed = 20f;


	[Export] private Terrain terrain;
	/*OnReady*/ private Camera3D camera;
	/*OnReady*/ private RayCast3D rayCast;
	/*OnReady*/ private MeshInstance3D terrainNode;


    /*OnReady*/ private World world;

	private float voxelSize = .5f;
	private int brushRadius = 4; // (voxels)

    private float globalPitch = 0f;
    private float globalRoll = 0f;

    public override void _Ready() {

		camera = GetNode<Camera3D>("Camera");
		rayCast = GetNode<RayCast3D>("Camera/RayCast3D");

		terrainNode = terrain.GetNode<MeshInstance3D>("MeshInstance3D");

		Input.MouseMode = Input.MouseModeEnum.Captured;

        world = (World)GetParent();
		
    }


	public override void _PhysicsProcess(double delta) {

        
        Vector3 dir = GetDown();
    
        globalPitch = (float) Mathf.RadToDeg(Math.Asin(Math.Clamp(-dir.Z, -1.0, 1.0)));
        globalRoll = (float) Mathf.RadToDeg(Math.Atan2(dir.X, -dir.Y));

        RotationDegrees = new Vector3(globalPitch, RotationDegrees.Y, globalRoll);

		HandleMovement((float)delta);
		UpdateTerrain();

		if (Input.IsActionJustPressed("`"))
			GetTree().Quit(); 

	}

	private void HandleMovement(float delta) {
		Vector3 velocity = Velocity;

		// Add the gravity.
		if (!IsOnFloor()) {
			velocity += GetDown() * delta * 900.8f;
		}

		// Handle Jump.
		if (Input.IsActionJustPressed("ui_accept") && IsOnFloor()) {
			velocity.Y = JumpVelocity;
		}

        if (Input.IsActionJustPressed("ui_cancel")) {
			Input.MouseMode = Input.MouseModeEnum.Visible;
		}

        Basis cameraYawBasis = new Basis(Vector3.Up, camera.Rotation.Y);
		Vector2 inputDir = Input.GetVector("a", "d", "w", "s");
		Vector3 direction = (Transform.Basis * cameraYawBasis * new Vector3(inputDir.X, 0, inputDir.Y)).Normalized();
        

        if (direction != Vector3.Zero && IsOnFloor()) {
			velocity.X = direction.X * MoveSpeed;
            velocity.Y = direction.Y * MoveSpeed;
			velocity.Z = direction.Z * MoveSpeed;
		} 
		else if (IsOnFloor()) {
			velocity.X = Mathf.MoveToward(Velocity.X, 0, MoveSpeed);
            velocity.Y = Mathf.MoveToward(Velocity.Y, 0, MoveSpeed);
			velocity.Z = Mathf.MoveToward(Velocity.Z, 0, MoveSpeed);
		}
		
        // GD.Print(RotationDegrees);

		Velocity = velocity;
		MoveAndSlide();
	}

    private Vector3 GetDown()
    {
        return (world.GetCenter() - GlobalPosition).Normalized();
    }

	public override void _Input(InputEvent @event) {
		if (@event is InputEventMouseMotion mouseMotion) {	
			float localPitch = camera.RotationDegrees.X - mouseMotion.Relative.Y * Sensitivity;
			float localYaw = camera.RotationDegrees.Y - mouseMotion.Relative.X * Sensitivity;

			localPitch = Mathf.Clamp(localPitch, -90f, 90f);
            
            camera.RotationDegrees = new Vector3(localPitch, localYaw, camera.RotationDegrees.Z);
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

		terrain.SetVoxelInRadius(x, y, z, brushRadius, dig ? 0 : 1);
	}
}
