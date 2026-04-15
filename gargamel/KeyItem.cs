using Godot;
using System;

public partial class KeyItem : Area2D
{
	private bool sebrano = false; // Pojistka, aby se to nespustilo dvakrát

	private void _on_body_entered(Node2D body)
	{
		if (body.IsInGroup("player") && !sebrano)
		{
			sebrano = true;
			SeberMinci();
		}
	}

	private async void SeberMinci()
	{
		GD.Print("Mince letí nahoru!");

		// 1. Vytvoříme Tween
		Tween tween = CreateTween();

		// 2. Nastavíme, aby se Tween spustil paralelně (víc věcí naráz)
		tween.SetParallel(true);

		// 3. Animace pohybu nahoru (o 30 pixelů výš během 0.3 sekundy)
		tween.TweenProperty(this, "position", Position + new Vector2(0, -30), 0.3f)
			 .SetTrans(Tween.TransitionType.Sine);

		// 4. Animace zmizení (průhlednost na 0)
		tween.TweenProperty(this, "modulate:a", 0.0f, 0.3f);

		// 5. Počkáme, až animace skončí (await)
		await ToSignal(tween, "finished");

		// 6. Resetování scény
		GD.Print("Resetuji scénu...");
		GetTree().ChangeSceneToFile("res://Kacnl.tscn");
	}
}
