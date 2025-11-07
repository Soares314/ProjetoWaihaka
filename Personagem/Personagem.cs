using Godot;
using System;

public partial class Personagem : CharacterBody2D
{
    public Jogador jogadorNoJogo;

    public override void _Ready()
    {
        Scale = 2.5f * Scale;
        jogadorNoJogo = GetParent().GetNodeOrNull<Jogador>("Jogador");
        jogadorNoJogo.JogadorInteragiu += OnJogadorInteragiu;
    }

    public void OnJogadorInteragiu(GodotObject objetoInteragindo)
    {
        if(this == objetoInteragindo)
        {
            GD.Print("Interagiu");
            GD.Print(this);
        }
    }
}
