using Godot;
using System;

public partial class Hello : Node
{
	private double _clock;
	private int _seconds;
	private string _name = "Morgan.EXE";
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		GD.Print($"{_name}");
		GD.Print("Kettle Halt is open.");
		GD.Print($"Godot {Engine.GetVersionInfo()["string"]}");
		GD.Print($".NET {System.Environment.Version}");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		_clock += delta;
		if (_clock >= 1.0)
		{
			_clock -= 1.0;
			_seconds++;
			if (_seconds >= 5)
			{
				GD.Print("Tea is ready");
				SetProcess(false);
			}
			else
			{
				GD.Print($"{_seconds} s: the kettle is getting warm");
			}
			
		}
	}
}
