using Godot;
using System;

public partial class Enemy : CharacterBody2D
{
	[Export] public float Speed = 80f;
	[Export] public float Gravity = 900f;
	[Export] public float DetectionRange = 150f;
	[Export] public float KillRange = 80f;
	[Export] public int MaxHP = 1;

	private int currentHP;
	private float damageCooldown = 1f;
	private float damageTimer = 0f;

	// Nové proměnné pro pohyb
	private int direction = 1; // 1 = doprava, -1 = doleva
	private RayCast2D floorChecker;

	private Player player;
	private Sprite2D sprite;
	private ProgressBar hpBar;

	public override void _Ready()
	{
		sprite = GetNode<Sprite2D>("Sprite2D");
		floorChecker = GetNode<RayCast2D>("RayCast2D"); // Najdeme náš paprsek
		player = GetTree().GetFirstNodeInGroup("player") as Player;
		
		currentHP = MaxHP;
		hpBar = GetNode<ProgressBar>("ProgressBar");

		if (hpBar != null)
		{
			hpBar.MaxValue = MaxHP;
			hpBar.Value = currentHP;
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;

		if (!IsOnFloor())
			velocity.Y += Gravity * (float)delta;

		damageTimer -= (float)delta;

		// --- LOGIKA POHYBU ---
		if (player != null)
		{
			float distance = GlobalPosition.DistanceTo(player.GlobalPosition);

			if (distance <= DetectionRange)
			{
				// Pokud vidí hráče, jde po něm (tvůj původní kód)
				direction = Math.Sign(player.GlobalPosition.X - GlobalPosition.X);
			}
			else
			{
				// Pokud hráče nevidí, hlídkuje a otáčí se na krajích
				// Pokud narazí do zdi nebo není pod ním zem
				if (IsOnWall() || !floorChecker.IsColliding())
				{
					direction *= -1; // Otočit směr
				}
			}
			
			velocity.X = direction * Speed;
			
			// Posuneme RayCast před nepřítele ve směru chůze
			// (předpokládáme, že 20px dopředu stačí)
			floorChecker.Position = new Vector2(direction * 20, 0);

			// Útoky (tvůj původní kód)
			if (distance <= KillRange && Input.IsActionJustPressed("Kill"))
			{
				TakeDamage(1);
			}

			if (distance < 45f && damageTimer <= 0)
			{
				player.TakeDamage(1);
				damageTimer = damageCooldown;
			}
		}

		Velocity = velocity;
		MoveAndSlide();

		// Správné otáčení spritu
		if (direction != 0)
			sprite.FlipH = direction < 0;
	}

	public void TakeDamage(int damage)
	{
		currentHP -= damage;
		if (hpBar != null) hpBar.Value = currentHP;
		if (currentHP <= 0) Die();
	}

	private void Die() => QueueFree();
}
