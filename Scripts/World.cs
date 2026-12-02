using Godot;
using System;

public enum VoxelType{
    air = 0,
    ground = 1,

};

public partial class World : Node3D{
    private FastNoiseLite noise = new FastNoiseLite();


    [Export]
    private Terrain terrain;
    [Export]
    private int worldSize;
    [Export]
    private float voxelSize;
    [Export] 
    private float chunkWorldSize = 8f;
    [Export]
    private int noiseSeed;
    [Export]
    private float noiseFrequency;

    public override void _Ready(){
        setNoiseParams();
        generateWorld();
        terrain.generateMesh();
    }

    //samples noise and sets voxels
    public void generateWorld(){
        int resolution = (int)(worldSize / voxelSize) + 1;
        terrain.setWorldSize(resolution, voxelSize);
        for(int x = 0; x < resolution; x++){
            for(int y = 0; y < resolution; y++){
                for(int z = 0; z < resolution; z++){
                    //get value from gd.fastNoise map value from 0->1
                    float value = (noise.GetNoise3D(x * voxelSize,y * voxelSize,z * voxelSize) + 1) / 2;
                    terrain.setVoxel(x,y,z,value);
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
