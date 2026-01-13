using Godot;
using System;

public partial class CamSync : Node
{
	[Export]
	public Node3D world1;
	[Export]
	public Node3D world2;

	public Camera3D cam1;
    public Camera3D cam2;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		//Node3D camHold = (Node3D)world1.FindChild("CamHolder");
        //cam1 = (Camera3D)camHold.FindChild("Camera3D");
        cam1 = (Camera3D)world1.FindChild("Camera3D");
        cam2 = (Camera3D)world2.FindChild("Camera3D");

		GD.Print("cam1valid : " + (cam1 == null) + " cam2valid : " + (cam2 == null));
		GD.Print("cam1 : " + cam1.GlobalPosition + " cam2valid : " + cam1.GlobalPosition);

		ProcessPriority = 20;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
        //GD.Print("cam1 : " + cam1.GlobalPosition + " cam2valid : " + cam2.GlobalPosition);
		cam2.GlobalPosition = cam1.GlobalPosition / 100;
        cam2.GlobalRotation = cam1.GlobalRotation;
	}
}
