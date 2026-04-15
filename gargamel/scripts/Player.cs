using Godot;
using System;
using System.Threading.Tasks;

public partial class Player : CharacterBody2D
{
	[ExportGroup("Movement Settings")]
	[Export] public float Speed = 600f;
	[Export] public float JumpVelocity = -850f;
	[Export] public float Gravity = 2400f;
	[Export] public float Friction = 0.25f;
	[Export] public float Acceleration = 0.2f;

	[ExportGroup("Dash Settings")]
	[Export] public float DashForce = 2000f;
	[Export] public float DashDuration = 0.12f;
	[Export] public float DashCooldown = 0.8f;
	
	private bool isDashing = false;
	private bool canDash = true;

	private Sprite2D sprite;
	private AnimatedSprite2D animatedSprite;

	private float coyoteTime = 0.15f; 
	private float coyoteCounter = 0f;
	private float jumpBufferTime = 0.15f;
	private float jumpBufferCounter = 0f;

	[ExportGroup("Stats")]
	[Export] public int MaxHP = 1;
	private int currentHP;
	private ProgressBar hpBar;

	public override void _Ready()
	{
		AddToGroup("player");
		currentHP = MaxHP;

		hpBar = GetNodeOrNull<ProgressBar>("CanvasLayer/ProgressBar");

		sprite = GetNode<Sprite2D>("Sprite2D");
		animatedSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");

		UpdateHPUI();
		
		FloorSnapLength = 8.0f; 
		FloorConstantSpeed = true;
		FloorMaxAngle = Mathf.DegToRad(45f);
	}

	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;

		// --- GRAVITY ---
		if (IsOnFloor())
		{
			coyoteCounter = coyoteTime;
			if (!isDashing && velocity.Y > 0) velocity.Y = 0;
		}
		else
		{
			coyoteCounter -= (float)delta;
			if (!isDashing)
				velocity.Y += Gravity * (float)delta;
		}

		// --- JUMP BUFFER ---
		if (Input.IsActionJustPressed("mezernik"))
			jumpBufferCounter = jumpBufferTime;
		else
			jumpBufferCounter -= (float)delta;

		// --- JUMP ---
		if (jumpBufferCounter > 0 && coyoteCounter > 0)
		{
			velocity.Y = JumpVelocity;
			jumpBufferCounter = 0f;
			coyoteCounter = 0f;
		}

		// --- MOVEMENT ---
		Vector2 direction = Input.GetVector("doleva", "doprava", "nahoru", "dolu");

		// --- DASH ---
		if (Input.IsActionJustPressed("sprint") && canDash && direction.X != 0)
			PerformDash(direction.X);

		if (isDashing)
		{
			velocity.X = direction.X * DashForce;
			velocity.Y = 0;
		}
		else
		{
			if (direction.X != 0)
				velocity.X = Mathf.Lerp(velocity.X, direction.X * Speed, Acceleration);
			else
				velocity.X = Mathf.Lerp(velocity.X, 0, Friction);
		}

	Velocity = velocity;

// --- ANIMACE ---

// FLIP
if (direction.X != 0)
	animatedSprite.FlipH = direction.X < 0;

// DASH animace
if (isDashing)
{
	if (animatedSprite.Animation != "dash")
		animatedSprite.Play("dash");
}
else if (!IsOnFloor() && velocity.Y < 0)
{
	// JUMP
	if (animatedSprite.Animation != "jump")
		animatedSprite.Play("jump");
}
else if (!IsOnFloor() && velocity.Y > 0)
{
	
	if (animatedSprite.Animation != "fall")
		animatedSprite.Play("fall");
}
else if (IsOnFloor() && Mathf.Abs(velocity.X) > 30f)
{
	// RUN
	if (animatedSprite.Animation != "run")
		animatedSprite.Play("run");
}
else if (IsOnFloor())
{
	// IDLE
	if (animatedSprite.Animation != "idle")
		animatedSprite.Play("idle");
}

MoveAndSlide();
	}

	private async void PerformDash(float directionX)
	{
		isDashing = true;
		canDash = false;
		await ToSignal(GetTree().CreateTimer(DashDuration), "timeout");
		isDashing = false;
		await ToSignal(GetTree().CreateTimer(DashCooldown), "timeout");
		canDash = true;
	}

	public void TakeDamage(int damage)
	{
		currentHP -= damage;
		UpdateHPUI();
		if (currentHP <= 0) Die();
	}
	
	private void UpdateHPUI()
	{
		if (hpBar != null) hpBar.Value = currentHP;
	}

	private void Die() => GetTree().ReloadCurrentScene();
}
