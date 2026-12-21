using Godot;
using Godot.Collections;
using System;
using System.Net.WebSockets;
using System.Diagnostics;
using System.Threading.Tasks;

namespace LogaNick.Scripts;

public enum WorldType {
    noise = 0,
    sphere = 1,
};

[Tool]
public partial class World : Node3D {
    private readonly FastNoiseLite noise = new FastNoiseLite();

    private bool usingNoise = true;

    private WorldType _worldType = WorldType.noise;

	/*OnReady*/ private Terrain terrain;
    [Export] private WorldType worldType {
        get => _worldType;
        set {
            _worldType = value;
            usingNoise = value == WorldType.noise;

            // Tells the Inspector to refresh and re-run _ValidateProperty
            NotifyPropertyListChanged();
        }
    }

	[Export] private int worldSize;
	[Export] private float voxelSize;
	[Export] private float chunkWorldSize = 8f;

    [ExportGroup("Noise")]
	[Export] private int noiseSeed;
	[Export] private float noiseFrequency;

    [ExportGroup("SurfaceNoise")]
    [Export] private int surfaceNoiseSeed;
	[Export] private float surfaceHeight = 4f;
	[Export] private float surfaceNoiseFrequency = 0.1f;
    

    private Vector3 center;

    private static readonly (float minFrac, Terrain.VoxelType type)[] LAYERS = {
        (0.95f, Terrain.VoxelType.grass),
        (0.85f, Terrain.VoxelType.dirt),
        (0.55f, Terrain.VoxelType.crust),
        (0.20f, Terrain.VoxelType.mantle),
    };

    public override void _ValidateProperty(Dictionary property) {
        // Match the exact C# property name
        if (property["name"].AsString().StartsWith("noise")) {
            var usage = property["usage"].As<PropertyUsageFlags>();

            if (!usingNoise) {
                // Remove from Inspector, but keep PropertyUsageFlags.Storage so its value still saves
                usage &= ~PropertyUsageFlags.Editor;
            }
            else {
                // Show in Inspector
                usage |= PropertyUsageFlags.Editor;
            }

            property["usage"] = (int)usage;
        }
    }
	public override void _Ready() {
        if (Engine.IsEditorHint()) return;
        terrain = GetNode<Terrain>("Terrain");

		SetNoiseParams();
        if (worldType == WorldType.noise) {
            GenerateNoiseWorld();
        }
        else if (worldType == WorldType.sphere) {
		    GenerateSphereWorld();
        }
        center = GetGlobalPosition() + new Vector3(worldSize / 2, worldSize / 2, worldSize / 2);

        //atmosphere starts looking weird if you are beneath the world,
        //scale worldsize with the hills added on the planets surface
        int worldSizeMinusSurface = worldSize / 2 - (int)(surfaceHeight / voxelSize);
        setSkyParams(worldSizeMinusSurface, center);
		terrain.GenerateMesh();
	}
	
    public void GenerateSphereWorld() {
        int resolution = (int)(worldSize / voxelSize) + 1;
        terrain.SetWorldSize(resolution, voxelSize);

        float surfaceAmplitude = surfaceHeight / voxelSize;
        float center = (resolution - 1) / 2f; //middle voxel index
        float radius = center - surfaceAmplitude - 1f;


        var surfaceNoise = new FastNoiseLite {
            Seed = surfaceNoiseSeed,
            Frequency = surfaceNoiseFrequency,
            NoiseType = FastNoiseLite.NoiseTypeEnum.SimplexSmooth
        };

        //multithreaded!
        Parallel.For(0, resolution, x =>{
            for (int y = 0; y < resolution; y++) {
                for (int z = 0; z < resolution; z++) {
                    float dx = x - center, dy = y - center, dz = z - center;

                    //surface terrain
                    float dist = Mathf.Sqrt(dx*dx + dy*dy + dz*dz); //pythag thm
                    float surface = radius;
                    if(dist > radius * 0.8f){
                        float scale = radius * voxelSize / dist;
                        surface += surfaceNoise.GetNoise3D(dx * scale, dy * scale, dz * scale) * surfaceAmplitude;
                    } 

                    float frac = dist / surface;
                    byte type = 0; //air outside the sphere
                    if (frac <= 1f) {
                        type = (int)Terrain.VoxelType.core;
                        foreach (var layer in LAYERS) {
                            if (frac >= layer.minFrac) {
                                type = (byte)layer.type;
                                break;
                            }
                        }
                    }
                    terrain.SetVoxel(x, y, z, type);
                }
            }
        });
    }

    public void GenerateNoiseWorld () {
        int resolution = (int)(worldSize / voxelSize) + 1;
		terrain.SetWorldSize(resolution, voxelSize);
		for (int x = 0; x < resolution; x++) {
			for (int y = 0; y < resolution; y++) {
				for (int z = 0; z < resolution; z++) {
					//get value from gd.fastNoise map value from 0->1
					byte value = (byte)((noise.GetNoise3D(x * voxelSize, y * voxelSize, z * voxelSize) + 1) / 2);
					terrain.SetVoxel(x, y, z, value);
				}
			}
		}
    }

    private void SetNoiseParams() {
        noise.SetSeed(noiseSeed);
        noise.SetFrequency(noiseFrequency);
        noise.SetNoiseType(FastNoiseLite.NoiseTypeEnum.Value);
    }

    public Vector3 GetPlanetCenter() {
        return center;
    }

    public int getWorldRadius(){
        return worldSize / 2;
    }

    public void setSkyParams(int wr, Vector3 c){
        Sky sky = GetNode<Sky>("Sky");
        sky.setSkyParams(wr,c);
    }
}
