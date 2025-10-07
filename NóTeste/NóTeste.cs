using Godot;
using System;

public partial class NóTeste : Node
{
    public int Numero = 100;
    public bool GostoDeGoiaba = false;
    private float NumeroQuebrado = 0.1f;
    private double NumeroGrande = 0.1;
    private string Texto = "Olá ";
    private char Letra = 'h';
    public override void _Ready()
    {
        GD.Print(Calcular(200, '/', 10));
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
