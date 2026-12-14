using Godot;
using System;

public partial class player : RigidBody2D
{/*
	[Export] public float MoveSpeed = 250f;
	[Export] public float JumpForce = 420f;
	[Export] public float Gravity = 980f;

	public Intentions WantsTo {get;} = new Intentions();
	private PlayerInput _playerInput = new PlayerInput();

	private Area2D groundArea;
	private bool isGrounded;
	


	public override void _Ready()
	{
		ContactMonitor = true;
		MaxContactsReported = 4;
		LockRotation = true;
		GravityScale = 0f;

		groundArea = GetNodeOrNull<Area2D>("GroundArea");
		if(groundArea != null)
		{
			groundArea.BodyEntered += OnGroundBodyEntered;
			groundArea.BodyExited += OnGroundBodyExited;			
		}
	}

	public override void _Process(double delta)
	{
		_playerInput.Update(WantsTo);
	}

	public override void _PhysicsProcess(double delta)
	{
		ApplyMovement((float)delta);		
	}
	private void OnGroundBodyEntered(Node2D body)
	{
		
	}
	private void OnGroundBodyExited(Node2D body)
	{
		
	}

	private void ApplyMovement(float delta)
	{
		float dirX = 0f;
		if(WantsTo.MoveLeft) dirX -= 1f;
		if(WantsTo.MoveRight) dirX += 1f;

		Vector2 velocity = LinearVelocity;
		velocity.X = dirX * MoveSpeed;

		velocity.Y += Gravity * delta;

		if(WantsTo.Jump && isGrounded)
		{
			velocity.Y = -JumpForce;
			isGrounded = false;
		}

		LinearVelocity = velocity;
	}*/
}
