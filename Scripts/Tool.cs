using Godot;
using LogaNick.Scripts;
using System;

[GlobalClass]
public partial class Tool : Node3D {
	[Export] private int brushRadius;
	[Export] private float cooldownInterval;
	[Export] private float range;
	[Export] private int strength;
	/*OnReady*/ private Camera3D camera;
	/*OnReady*/ private RayCast3D rayCast;
	/*OnReady*/ private AnimationPlayer animationPlayer;

	private Timer timer;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready() {
		camera = GetParent<Camera3D>();
		rayCast = camera.GetNode<RayCast3D>("RayCast3D");
		animationPlayer = GetNode<AnimationPlayer>("AnimationPlayer");

		if (cooldownInterval > 0) {
			timer = new Timer();
			timer.SetWaitTime(cooldownInterval);
			timer.SetOneShot(true);
			AddChild(timer);
		}
	}

	public virtual void Dig(Terrain terrain) {
		if (IsOnCooldown()) {
			return;
		}

		PlayAnimation("Use");
		
		Dig(new Vector3(0, 0, -range), terrain);
	}

	public void Dig(Vector3 castVector, Terrain terrain) {
		
		if (cooldownInterval > 0)
			timer.Start();

		rayCast.SetTargetPosition(castVector);


		rayCast.ForceRaycastUpdate();
		if (!rayCast.IsColliding()) {
			return;
		}

		Vector3 hitPos = rayCast.GetCollisionPoint();
		Vector3 normal = rayCast.GetCollisionNormal();

		terrain.DeleteTerrain(hitPos, normal, brushRadius, strength);
	}

	public float GetRange() {
		return range;
	}

	public bool IsOnCooldown() {
		return cooldownInterval > 0 && timer.GetTimeLeft() > 0;
	}

	public void PlayAnimation(string animationName) {
		animationPlayer.Play(animationName);
	}
}
