using Godot;
using System;

public partial class Voxels : Node
{
	private int worldSize = 64;
	private int[,,] voxelArr;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready(){
 		voxelArr = new int[worldSize,worldSize,worldSize];
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta){
	}

	public int[,,] getVoxelArr(){
		return voxelArr;
	}

	public void setVoxel(int x, int y, int z, float type){
		voxelArr[x,y,z] = type > 0.5? 1 : 0;
	}

	public int getVoxel(int x, int y, int z){
		return voxelArr[x,y,z];
	}
}
