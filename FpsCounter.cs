using Godot;
using System;

public partial class FpsCounter : Label
{
    float delay = 0;
    int fps = 0;

    public override void _Process(double delta)
    {
        delay += (float)delta;

        if (delay > 0.05f)
        {
            fps = (int)(1 / delta);
            delay = 0;
        }
        
        Text = fps + "FPS";
    }
}
