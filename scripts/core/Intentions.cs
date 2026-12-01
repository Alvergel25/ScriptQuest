using Godot;
using System;

public partial class Intentions
{
	// Movement
    public bool Jump { get; set; }
    public bool MoveRight { get; set; }
    public bool MoveLeft { get; set; }
    public bool Crouch { get; set; }

    // Combat
    public bool Attack { get; set; }
    public bool Shoot { get; set; }
    public bool Reload { get; set; }

    // Interaction
    public bool Interact { get; set; }
}
