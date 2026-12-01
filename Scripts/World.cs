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
    private int noiseSeed;
    [Export]
    private float noiseFrequency;

    public override void _Ready(){
        setNoiseParams();
        generateWorld();
        terrain.generate();
    }

    public void generateWorld(){
        terrain.setWorldSize(worldSize);
        for(int x = 0; x < worldSize; x++){
            for(int y = 0; y < worldSize; y++){
                for(int z = 0; z < worldSize; z++){
                    //get value from gd.fastNoise map value from 0->1
                    float value = (noise.GetNoise3D(x,y,z) + 1) / 2;
                    terrain.setVoxel(x,y,z,value);
                }
            }
        }
    }

    public void setNoiseParams(){
        noise.Seed = noiseSeed;
        noise.Frequency = noiseFrequency;
        noise.NoiseType = FastNoiseLite.NoiseTypeEnum.Simplex;
    }
}
