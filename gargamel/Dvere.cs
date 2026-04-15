using Godot;
using System;

public partial class Dvere : Area2D
{
	private bool _playerInRange = false;

	// Přidej si referenci na Sprite2D (ujisti se, že se tak jmenuje v editoru)
	[Export] public Sprite2D dvereSprite; 
	// Přidej si referenci na novou texturu, kterou tam chceš plácnout
	[Export] public Texture2D otevreneDvereTexture;

	public override void _Process(double delta)
	{
		if (_playerInRange && Input.IsActionJustPressed("Kill"))
		{
			// Už nespouštíme ChangeScene přímo, ale přes naši novou logiku
			ProvedAkciAPrepni();
		}
	}

	private async void ProvedAkciAPrepni()
	{
		// 1. Změna spritu
		if (dvereSprite != null && otevreneDvereTexture != null)
		{
			dvereSprite.Texture = otevreneDvereTexture;
		}

		// 2. Čekání (např. 1.5 sekundy)
		// Vytvoříme jednorázový timer přímo v kódu
		await ToSignal(GetTree().CreateTimer(1.5), SceneTreeTimer.SignalName.Timeout);

		// 3. Přepnutí scény
		GetTree().ChangeSceneToFile("res://Lobby.tscn");
	}

	// --- Signály zůstávají stejné ---
	private void _on_body_entered(Node2D body)
	{
		if (body.IsInGroup("player")) _playerInRange = true;
	}

	private void _on_body_exited(Node2D body)
	{
		if (body.IsInGroup("player")) _playerInRange = false;
	}
}
