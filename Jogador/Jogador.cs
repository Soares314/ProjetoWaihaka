using Godot;
using System;

public partial class Jogador : CharacterBody2D
{
    [Export]
    private float Velocidade = 50;
    private AnimatedSprite2D AnimacaoJogador;

    //Roda quando o nó entra na árvore de nós
    public override void _Ready()
    {
        Scale = 2.5f * Scale;
        AnimacaoJogador = GetNode<AnimatedSprite2D>("Animação do Jogador");
    }
    
    //Método de renderização do jogador
    private void AnimeJogador()
    {

        if (Velocity.X > 0)
        {
            AnimacaoJogador.FlipH = false;
            AnimacaoJogador.Play("AndarDireita");
        }
        if (Velocity.X < 0)
        {
            AnimacaoJogador.FlipH = true;
            AnimacaoJogador.Play("AndarDireita");
        }
        if (Velocity.Y > 0)
        {
            AnimacaoJogador.Play("AndarBaixo");
        }
        if (Velocity.Y < 0)
        {
            AnimacaoJogador.Play("AndarCima");
        }
    }

    //Roda à todo frame
    public override void _Process(double delta)
    {
        //Determina que direção jogador andará
        Vector2 direcao = Vector2.Zero;
        if (Input.IsActionPressed("MoverDireita"))
        {
            direcao.X += 1;
        }
        if (Input.IsActionPressed("MoverEsquerda"))
        {
            direcao.X -= 1;
        }
        if (Input.IsActionPressed("MoverCima"))
        {
            direcao.Y -= 1;
        }
        if (Input.IsActionPressed("MoverBaixo"))
        {
            direcao.Y += 1;
        }

        if (direcao != Vector2.Zero)
        {
            Velocity = direcao * Velocidade;
        }
        else
        {
            Velocity = Vector2.Zero;
        }

        MoveAndSlide();
        AnimeJogador();
    }

}
