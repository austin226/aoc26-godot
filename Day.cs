using Godot;

namespace aoc26godot;

public abstract partial class Day : HBoxContainer
{
	[Export(PropertyHint.MultilineText)] public string TestInput { get; set; }
	[Export] public int ExpectOutput1 { get; set; }
	[Export(PropertyHint.MultilineText)] public string PuzzleInput { get; set; }

	protected abstract int DayNumber { get; }
	
	public override void _Ready()
	{
		var testOutput1 = Part1(TestInput);
		if (testOutput1 == ExpectOutput1)
		{
			GetNode<Control>("%Part1OK").Show();

			var realOutput1 = Part1(PuzzleInput);
			GD.Print(realOutput1);
			GetNode<Label>("%RealOutput").Text = $"{realOutput1}";
		}
		else
		{
			GetNode<Control>("%Part1Error").Show();
			GD.PushError($"Day {DayNumber} Part 1: Expect '{ExpectOutput1}', actual '{testOutput1}'");
		}
	}

	protected abstract int Part1(string input);
}