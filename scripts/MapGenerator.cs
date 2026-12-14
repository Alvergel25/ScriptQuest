using Godot;
using System;

public partial class MapGenerator : Node
{
	[Export] public int TileSize = 100;
	[Export] public string TilesBaseFolder = "res://assets/tiles";

	private readonly Dictionary<char, string> _chartToType = new()
	{
		{'0', null},
		{'1', "circuit"}
	};

	//[,] significa bidimensional, a mas ',' mas dimensiones
	private string[,] _gridTypes;
	private Sprite2D[,] _gridSprites;
	private int _width;
	private int _height;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
