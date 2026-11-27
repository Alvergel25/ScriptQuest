using Godot;
using System;

//partial permite tener la clase dividida en varios scripts, es mas util para la funcionalidad de godot por debajo que para el desarrollador, aun que podemos hacer cosas con el
public partial class player : CharacterBody2D
{
	private float speed;
	private float runMultiplier;
	private float jumpForce;
	private float gravity;

	private Key rightKey, leftKey, jumpKey, runKey;

	private bool isGrounded;

	private RayCast2D floorRay;

	//Equivalente a Start() se ejecuta al entrar en escena
	public override void _Ready(){
		speed = 300.0f;
		runMultiplier = 1.5f;
		jumpForce = -400.0f;
		gravity = 980.0f;

		rightKey = Key.D;
		leftKey = Key.A;
		jumpKey = Key.Space;
		runKey = Key.Shift;

		isGrounded = false;

		floorRay = GetNodeOrNull<RayCast2D>("FloorRay");
	}

	//Equivalente a Update() se ejecuta en bucle cada frame
	public override void _Process(double delta){
		float deltaTime = (float)delta;

		//Creamos una variable con la velocidad actual del CharacterBody2D
		Vector2 currentVelocity = Velocity;

		isGrounded = floorRay != null && floorRay.IsColliding();

		float directionX = 0.0f;
		if(Input.IsKeyPressed(rightKey)){
			directionX = 1.0f;
		}else if(Input.IsKeyPressed(leftKey)){
			directionX = -1.0f;
		}

		float currentSpeed = speed;
		if(Input.IsKeyPressed(runKey)){
			currentSpeed *= runMultiplier;
		}
		currentVelocity.X = directionX * currentSpeed;

		if(Input.IsKeyJustPressed(jumpKey) && isGrounded){
			currentVelocity.Y = jumpForce;
			isGrounded = false;
		}

		if(!isGrounded){
			currentVelocity.Y += gravity * deltaTime;
		}else{
			currentVelocity.Y = 0.0f;
		}

		Position += currentVelocity * deltaTime;
		

		Velocity = currentVelocity;
		MoveAndSlide();
	}
}
