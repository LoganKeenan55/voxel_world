using Godot;
using Godot.Collections;
using System;


public enum WorldType
{
    noise = 0,
    sphere = 1,
};

[Tool]
public partial class World : Node3D{
    private FastNoiseLite noise = new FastNoiseLite();

    private bool usingNoise = true;

    private WorldType _worldType = WorldType.noise;


	/*OnReady*/ private Terrain terrain;
    [Export] private WorldType worldType {
        get => _worldType;
        set
        {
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

    public override void _ValidateProperty(Dictionary property)
    {
        // Match the exact C# property name
        if (property["name"].AsString().StartsWith("noise"))
        {
            var usage = property["usage"].As<PropertyUsageFlags>();

            if (!usingNoise)
            {
                // Remove from Inspector, but keep PropertyUsageFlags.Storage so its value still saves
                usage &= ~PropertyUsageFlags.Editor;
            }
            else
            {
                // Show in Inspector
                usage |= PropertyUsageFlags.Editor;
            }

            property["usage"] = (int)usage;
        }
    }
	public override void _Ready(){
        if (Engine.IsEditorHint()) return;
        terrain = GetNode<Terrain>("Terrain");

		setNoiseParams();
        if (worldType == WorldType.noise)
        {
            generateNoiseWorld();
        }
        else if (worldType == WorldType.sphere) {
		    generateSphereWorld();
        }
		terrain.generateMesh();
	}
    private static readonly (float minFrac, Terrain.VoxelType type)[] LAYERS = {
        (0.95f, Terrain.VoxelType.grass),
        (0.85f, Terrain.VoxelType.dirt),
        (0.55f, Terrain.VoxelType.crust),
        (0.20f, Terrain.VoxelType.mantle),
    };
	
    public void generateSphereWorld(){
        int resolution = (int)(worldSize / voxelSize) + 1;
        terrain.setWorldSize(resolution, voxelSize);

        float center = (resolution - 1) / 2f; //middle voxel index
        float radius = center;

        for (int x = 0; x < resolution; x++){
            for (int y = 0; y < resolution; y++){
                for (int z = 0; z < resolution; z++){
                    float dx = x - center, dy = y - center, dz = z - center;
                    float frac = Mathf.Sqrt(dx*dx + dy*dy + dz*dz) / radius;

                    int type = 0; //air outside the sphere
                    if (frac <= 1f){
                        type = (int)Terrain.VoxelType.core;
                        foreach (var layer in LAYERS){
                            if (frac >= layer.minFrac){
                                type = (int)layer.type;
                                break;
                            }
                        }
                    }
                    terrain.setVoxel(x, y, z, type);
                }
            }
        }
    }

    public void generateNoiseWorld ()
    {
        int resolution = (int)(worldSize / voxelSize) + 1;
		terrain.setWorldSize(resolution, voxelSize);
		for(int x = 0; x < resolution; x++){
			for(int y = 0; y < resolution; y++){
				for(int z = 0; z < resolution; z++){
					//get value from gd.fastNoise map value from 0->1
					int value = (int)(noise.GetNoise3D(x * voxelSize,y * voxelSize,z * voxelSize) + 1) / 2;
					terrain.setVoxel(x,y,z, value);
				}
			}
		}
    }

    public void setNoiseParams(){
        noise.Seed = noiseSeed;
        noise.Frequency = noiseFrequency;
        noise.NoiseType = FastNoiseLite.NoiseTypeEnum.Value;
    }
}
