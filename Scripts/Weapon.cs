using Godot;
using LogaNick.Scripts;
using System;

[GlobalClass]
public partial class Weapon : Tool {
	[Export] private float degreeAccuracy;
	[Export] private int roundsPerShot;
	// Called when the node enters the scene tree for the first time.
	public override void Dig(Terrain terrain) {
		if (IsOnCooldown()) return;

		PlayAnimation("Fire");

		terrain.BeginBatch();
		for (int i = 0; i < roundsPerShot; i++) {
			float offsetAngle = (float) Random.Shared.NextDouble() * Mathf.DegToRad(degreeAccuracy);
			Vector3 offsetVector = new Vector3(0, 0, -GetRange()).Rotated(Vector3.Left, offsetAngle);
			offsetVector = offsetVector.Rotated(Vector3.Forward, (float)(Random.Shared.NextDouble() * Math.Tau));
			Dig(offsetVector, terrain);
		}
		terrain.EndBatch();
		
	}
}
