using Godot;
using System;

public partial class NóTeste : Node
{
    public override void _Ready()
    {
        GD.Print(Calcular(200, '/', 10));
    }

    public void OnBotãoDePausePressed()
    {
        GetTree().Paused = !GetTree().Paused;
    }
    private float Calcular(float numero1, char operacao, float numero2)
    {
        if (operacao == '+')
        {
            return numero1 + numero2;
        }
        else if (operacao == '-')
        {
            return numero1 - numero2;
        }
        else if (operacao == '*')
        {
            return numero1 * numero2;
        }
        else if (operacao == '/')
        {
            return numero1 / numero2;
        }
        else
        {
            return numero1;
        }
    }
}
