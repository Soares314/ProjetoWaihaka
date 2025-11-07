using Godot;
using System;

public partial class Jogador : CharacterBody2D
{
	private enum Sentido
	{
		direita,
		esquerda,
		cima,
		baixo
	}
	private Sentido SentidoJogador = Sentido.baixo;
	[Export]
	private float Velocidade = 50;
	private GodotObject ObjetoColidindo = null;
	[Signal]
	public delegate void JogadorInteragiuEventHandler(GodotObject objetoInteragindo);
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

		if (SentidoJogador == Sentido.direita)
		{
			AnimacaoJogador.FlipH = false;
			if (Velocity != Vector2.Zero)
				AnimacaoJogador.Play("AndarDireita");
			else
				AnimacaoJogador.Play("ParadoDireita");
		}
		if (SentidoJogador == Sentido.esquerda)
		{
			AnimacaoJogador.FlipH = true;
			if (Velocity != Vector2.Zero)
				AnimacaoJogador.Play("AndarDireita");
			else
				AnimacaoJogador.Play("ParadoDireita");
		}
		if (SentidoJogador == Sentido.baixo)
		{
			if (Velocity != Vector2.Zero)
				AnimacaoJogador.Play("AndarBaixo");
			else
				AnimacaoJogador.Play("ParadoBaixo");
		}
		if (SentidoJogador == Sentido.cima)
		{
		   if (Velocity != Vector2.Zero)
				AnimacaoJogador.Play("AndarCima");
			else
				AnimacaoJogador.Play("ParadoCima");
		}
	}

    //Roda à todo frame
    public override void _PhysicsProcess(double delta)
	{
		Vector2 direcao = Vector2.Zero;

		//Pega a entrada do jogador
		if(ObjetoColidindo != null && Input.IsActionJustPressed("Interagir"))
        {
			EmitSignal(SignalName.JogadorInteragiu, ObjetoColidindo);
        }

		if (Input.IsActionPressed("MoverDireita"))
		{
			direcao.X += 1;
			SentidoJogador = Sentido.direita;
		}
		if (Input.IsActionPressed("MoverEsquerda"))
		{
			direcao.X -= 1;
			SentidoJogador = Sentido.esquerda;
		}
		if (Input.IsActionPressed("MoverCima"))
		{
			direcao.Y -= 1;
			SentidoJogador = Sentido.cima;
		}
		if (Input.IsActionPressed("MoverBaixo"))
		{
			direcao.Y += 1;
			SentidoJogador = Sentido.baixo;
		}

		//Determina como o jogador andará
		direcao = direcao.Normalized();

		Velocity = direcao * Velocidade;

		MoveAndSlide();

		// Indentifica se o jogador colidiu com algo e armazena onde
		KinematicCollision2D colisaoJogador = GetLastSlideCollision();

		if (colisaoJogador != null)
		{
			ObjetoColidindo = colisaoJogador.GetCollider();
		}
		else
		{
			ObjetoColidindo = null;
		}
		GD.Print(ObjetoColidindo);
		
		AnimeJogador();
	}

}
