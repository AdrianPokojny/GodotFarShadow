using Godot;
using System;

public partial class CamController : Camera3D
{
    Vector3 moveVector = Vector3.Zero;
    Node3D parentNode;

    float moveSpeed = 10;

    bool lockMouse = false;

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
	{
        parentNode = GetParentNode3D();

        Input.MouseMode = Input.MouseModeEnum.Captured;
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
        //GD.Print(moveVector);
        Vector3 dir = Vector3.Zero;
        //dir.Y = Transform.Basis.Y.Z * -moveVector.Z;//Questionable
        dir += Transform.Basis.Z * moveVector.Z;
        dir += Transform.Basis.X * moveVector.X;
        dir += Vector3.Up * moveVector.Y;
        parentNode.Translate(dir * (moveSpeed * (float)delta));
	}
    bool grabActive = false;
    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventMouseButton eventMouseButton)
        {
            if (eventMouseButton.Pressed && eventMouseButton.ButtonIndex ==  MouseButton.WheelUp)
            {
                moveSpeed *= 1.5f;
            }
            if (eventMouseButton.Pressed && eventMouseButton.ButtonIndex == MouseButton.WheelDown)
            {
                moveSpeed *= 0.5f;
            }
            if (eventMouseButton.ButtonIndex == MouseButton.Left)
            {
                if (eventMouseButton.Pressed)
                {
                    grabActive = true;
                }
                else
                {
                    grabActive = false;
                }
            }
        }
        if (@event is InputEventKey keyEvent && !keyEvent.Echo)//InputEventMouseButton mouseEvent
        {
            switch (keyEvent.Keycode)
            {
                case Key.Z:
                    if (keyEvent.Pressed)
                    {
                        moveVector += Vector3.Forward;
                    }
                    else
                    {
                        moveVector -= Vector3.Forward;
                    }
                    break;
                case Key.S:
                    if (keyEvent.Pressed)
                    {
                        moveVector += -Vector3.Forward;
                    }
                    else
                    {
                        moveVector -= -Vector3.Forward;
                    }
                    break;
                case Key.Q:
                    if (keyEvent.Pressed)
                    {
                        moveVector += -Vector3.Right;
                    }
                    else
                    {
                        moveVector -= -Vector3.Right;
                    }
                    break;
                case Key.D:
                    if (keyEvent.Pressed)
                    {
                        moveVector += Vector3.Right;
                    }
                    else
                    {
                        moveVector -= Vector3.Right;
                    }
                    break;
                case Key.A:
                    if (keyEvent.Pressed)
                    {
                        moveVector += -Vector3.Up;
                    }
                    else
                    {
                        moveVector -= -Vector3.Up;
                    }
                    break;
                case Key.E:
                    if (keyEvent.Pressed)
                    {
                        moveVector += Vector3.Up;
                    }
                    else
                    {
                        moveVector -= Vector3.Up;
                    }
                    break;
                case Key.Escape:
                    if (keyEvent.Pressed)
                    {
                        if (Input.MouseMode == Input.MouseModeEnum.Visible)
                        {
                            Input.MouseMode = Input.MouseModeEnum.Captured;
                            lockMouse = false;
                        }
                        else
                        {
                            Input.MouseMode = Input.MouseModeEnum.Visible;
                            lockMouse = true;
                        }
                    }
                    break;

                case Key.R:
                    if (keyEvent.Pressed)
                    {
                        Viewport viewport = GetViewport();

                        if (viewport.DebugDraw == 0)
                        {
                            GetViewport().DebugDraw = Viewport.DebugDrawEnum.Wireframe;
                        }
                        else
                        {
                            GetViewport().DebugDraw = 0;
                        }
                        
                        //viewport.DebugDraw = (Godot.Viewport.DebugDrawEnum)(((int)viewport.DebugDraw + 1) % 26);
                    }
                    break;
            }
        }

        float mouseSpeed = 200;

        if (@event is InputEventMouseMotion motionEvent && !lockMouse)
        {
            parentNode.RotateY(-motionEvent.Relative.X / mouseSpeed);
            RotateX(-motionEvent.Relative.Y / mouseSpeed);
            // While dragging, move the sprite with the mouse.
            //sprite.Position = motionEvent.Position;
        }
    }

}
