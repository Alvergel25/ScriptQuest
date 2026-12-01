using Godot;
using System;

public partial class PlayerInput
{
	public void Update(Intentions WantsTo)
    {
        // Movement
        WantsTo.Jump =
            Input.IsKeyPressed(Key.Space) ||
            Input.IsKeyPressed(Key.W) ||
            Input.IsKeyPressed(Key.Up);

        WantsTo.MoveRight =
            Input.IsKeyPressed(Key.D) ||
            Input.IsKeyPressed(Key.Right);

        WantsTo.MoveLeft =
            Input.IsKeyPressed(Key.A) ||
            Input.IsKeyPressed(Key.Left);

        WantsTo.Crouch =
            Input.IsKeyPressed(Key.S) ||
            Input.IsKeyPressed(Key.Down);

        // Combat
        WantsTo.Attack =
            Input.IsKeyPressed(Key.J);

        WantsTo.Shoot =
            Input.IsKeyPressed(Key.K);

        // Interaction
        WantsTo.Interact =
            Input.IsKeyPressed(Key.E);
    }
}
