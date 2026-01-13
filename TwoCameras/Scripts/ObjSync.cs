using Godot;
using System;

public partial class ObjSync : Node3D
{
    [Export]
    public Vector3 rotationAxis;
    [Export]
    public float rotationAngle;
    [Export]
    public Vector3 moveVector;
    [Export]
    public float moveMultiplier = 1;

    private bool moveActive = false;
    private float transformMult = 1;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
        if (moveActive)
        {
            if (rotationAxis != Vector3.Zero && rotationAngle != 0)
            {
                this.Rotate(rotationAxis, rotationAngle * transformMult);
            }
            this.Position = this.Position + (moveVector * moveMultiplier * transformMult);
        }
	}

    public override void _Input(InputEvent @event)
	{
        if (@event is InputEventKey keyEvent && !keyEvent.Echo)//InputEventMouseButton mouseEvent
        {
            switch (keyEvent.Keycode)
            {
                case Key.C:
                    if (keyEvent.Pressed)
                    {
                        moveActive = !moveActive;
                    }
                    break;
                case Key.V:
                    if (keyEvent.Pressed)
                    {
                        transformMult = transformMult * -1;
                    }
                    break;
            }
        }
    }
}
