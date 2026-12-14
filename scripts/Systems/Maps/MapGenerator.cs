using Godot;
using System;
using System.Collections.Generic;

public partial class MapGenerator : Node
{
	[Export] public int TileSize = 100;
	[Export] public string TilesBaseFolder = "res://assets/tiles";

	//Creamos un diccionario, es una tabla de traduccion clave -> valor
	private readonly Dictionary<char, string> _chartToType = new() //_chartToType es el nombre de la variable, _chartToType es el propio diccionario
	{//readonly es parecido a final, no se puede reasignar el valor tras inicializarlo (se pueden añadir elementos, pero no eliminar o cambiar los ya existentes)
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
		string[] mapRows =
		{
			"111111111111",
            "10001",
            "10001",
            "10001",
            "10001",
            "10001",
			"11111"
		};

		GenerateMap(mapRows);
	}

	public void GenerateMap(string[] rows)
	{
		ClearExistingMap();

		if(rows == null || rows.Length == 0)
		{
			return;
		}

		_height = rows.Length;
		_width = rows[0].Length;
		_gridTypes = new string[_width, _height];
		_gridSprites = new Sprite2D[_width, _height];

		//FASE 1: Colocar elementos iniciales (<tipo>_NULL)
		for(int y = 0; y < _height; y++)
		{
			string row = rows[y];
			for(int x = 0; x < _width; x++)
			{
				char ch = x < row.Length ? row[x] : '0';

				//Busca ch en el diccionario, si existe saca el valor encontrado en la variable tileType
				if(!_chartToType.TryGetValue(ch, out string tileType) || string.IsNullOrEmpty(tileType)) //Y si tileType vale null se deja ese hueco vacio
				{
					_gridTypes[x, y] = null;
					_gridSprites[x, y] = null;
					continue;
				}

				_gridTypes[x, y] = tileType;

				var sprite = new Sprite2D
				{
					Name = $"Tile_{x}_{y}_{tileType}_NULL",
					Position = new Vector2(x * TileSize, y * TileSize),
					Centered = false,
					Texture = LoadTileTexture(tileType, "NULL")
				};

				AddChild(sprite);
				_gridSprites[x, y] = sprite;
			}
		}

		//FASE 2: Comprobar contactos en las 4 direcciones y actualizar variante
		for(int y = 0; y < _height; y++)
		{
			for(int x = 0; x < _width; x++)
			{
				string currentType = _gridTypes[x, y];
				Sprite2D sprite = _gridSprites[x, y];

				if(currentType == null || sprite == null)
				{
					continue;
				}

				bool hasUp 		= IsSameType(x, y - 1, currentType);
				bool hasDown 	= IsSameType(x, y + 1, currentType);
				bool hasLeft 	= IsSameType(x - 1, y, currentType);
				bool hasRight 	= IsSameType(x + 1, y, currentType);

				string variant = BuildVariantSuffix(hasUp, hasDown, hasLeft, hasRight);

				sprite.Name = $"Tile_{x}_{y}_{currentType}_{variant}";
				sprite.Texture = LoadTileTexture(currentType, variant);
			}
		}
	}

	private bool IsSameType(int nx, int ny, string expectedType)
	{
		if(nx < 0 || nx >= _width || ny < 0 || ny >= _height)
		{
			return false;
		}
		return _gridTypes[nx, ny] == expectedType;
	}

	private static string BuildVariantSuffix(bool up, bool down, bool left, bool rigth)
	{
		if(!up && !down && !left && !rigth)
		{
			return "NULL";
		}

		//Orden UDLR: Up, Down, Left, Right
		string suffix = "";
		if(up) suffix += "U";
		if(down) suffix += "D";
		if(left) suffix += "L";
		if(rigth) suffix += "R";
		return suffix;
	}

	private Texture2D LoadTileTexture(string tileType, string variant)
	{
		string path = $"{TilesBaseFolder}/{tileType}/{tileType}_{variant}.png";
		if (ResourceLoader.Exists(path))
		{
			return GD.Load<Texture2D>(path);
		}

		// Fallback seguro a _NULL si falta esa variante concreta
		string fallbackPath = $"{TilesBaseFolder}/{tileType}/{tileType}_NULL.png";
		if (ResourceLoader.Exists(fallbackPath))
		{
			return GD.Load<Texture2D>(fallbackPath);
		}

		return null;
	}

	private void ClearExistingMap()
	{
		foreach (Node child in GetChildren())
		{
			child.QueueFree();
		}
	}
}
