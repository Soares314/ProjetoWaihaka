using Godot;
using System;

public partial class Sprite2d : Sprite2D
{
    public override void _Ready()
    {
        Rotation = 3.14f * 200;
        FlipV = true;
    }

}
