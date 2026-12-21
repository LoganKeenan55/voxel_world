using Godot;
using System;
using LogaNick.Scripts;

public partial class Sky : Node
{
	private Godot.Vector3 sunDir = new Godot.Vector3(0.0f,0.0f,0.0f); //for straight up (0.0f,1.0f,0.0f);
	private WorldEnvironment worldEnvironment;
	private DirectionalLight3D sun;
	private Camera3D camera;

	private float angle = 1.4f;

	//LUT settings
	private float planetRadius;
	private Vector3 planetCenter;
	[Export] private float sunSpeed = .5f;
	[Export] private float atmosphereHeight = 300.0f;
	[Export] private float scaleHeight = 3.0f;
	[Export] private float planetDensity = 1.0f;

	private const int LutW = 512; //sun angle (cos of angle between local up and sun)
	private const int LutH = 64;  //height above ground
	private const int bakeSteps = 64;

	public override void _Ready(){
		camera = GetParent().GetNode<CharacterBody3D>("Player").GetNode<Camera3D>("Camera");
		worldEnvironment = GetNode<WorldEnvironment>("WorldEnvironment");
		sun = GetNode<DirectionalLight3D>("Sun");
	}

	public override void _Process(double delta){
		float movement = sunSpeed * (float)delta;

		if (Input.IsActionPressed("e"))
		{
			angle += movement;
		}

		if (Input.IsActionPressed("q"))
		{
			angle -= movement;
		}


		angle += movement;

		sunDir.X = Mathf.Cos(angle);
		sunDir.Y = MathF.Sin(angle);
		sunDir.Z = 0.0f;
		sunDir = sunDir.Normalized();
		setSkyUniforms();

		Vector3 planetCenter = new Godot.Vector3(64.0f,64.0f,64.0f);
		sun.LookAt(sun.GlobalPosition - sunDir, Vector3.Back);
		Vector3 up = (camera.GlobalPosition - planetCenter).Normalized();
		sun.LightEnergy = Mathf.SmoothStep(0.0f, 0.2f, up.Dot(sunDir));
	}


	public void setSkyUniforms()
	{
		var skyResource = worldEnvironment.Environment.Sky;

		if(skyResource?.SkyMaterial is ShaderMaterial skyMat){
			skyMat.SetShaderParameter("cameraPosition", camera.GlobalPosition);
			skyMat.SetShaderParameter("sunDirection", sunDir.Normalized());
		}
	}

	private ImageTexture bakeLut(){
		var img = Image.CreateEmpty(LutW, LutH, false, Image.Format.Rf);
		float outer = planetRadius + atmosphereHeight;

		for (int y = 0; y < LutH; y++)
		{
			float h = (y + 0.5f) / LutH * atmosphereHeight;
			var pos = new Godot.Vector3(0.0f, planetRadius + h, 0.0f);

			for (int x = 0; x < LutW; x++)
			{
				float mu = (x + 0.5f) / LutW * 2.0f - 1.0f;
				var dir = new Godot.Vector3(Mathf.Sqrt(Mathf.Max(1.0f - mu * mu, 0.0f)), mu, 0.0f);

				float b = pos.Dot(dir);
				float c = pos.Dot(pos) - outer * outer;
				float rayLen = -b + Mathf.Sqrt(Mathf.Max(b * b - c, 0.0f));
				float ds = rayLen / bakeSteps;
				float depth = 0.0f;

				for (int i = 0; i < bakeSteps; i++)
				{
					var q = pos + dir * (ds * (i + 0.5f));
					float height = q.Length() - planetRadius;
					depth += (height < 0.0f ? planetDensity : Mathf.Exp(-height / scaleHeight)) * ds;
				}
				img.SetPixel(x, y, new Color(depth, 0.0f, 0.0f, 1.0f));
			}
		}

		return ImageTexture.CreateFromImage(img);
	}

	public void setSkyParams(int pr, Vector3 c){
		planetRadius = pr;
		planetCenter = c;

		if (worldEnvironment.Environment.Sky?.SkyMaterial is ShaderMaterial skyMat){
			skyMat.SetShaderParameter("sunLUT", bakeLut());
			skyMat.SetShaderParameter("planetRadius",planetRadius);
			skyMat.SetShaderParameter("atmosphereHeight",atmosphereHeight);
			skyMat.SetShaderParameter("scaleHeight",scaleHeight);
			skyMat.SetShaderParameter("planetCenter",planetCenter);
		}
	}

}