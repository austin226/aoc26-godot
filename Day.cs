using Godot;

namespace aoc26godot;

public abstract partial class Day : HBoxContainer
{
    [Export(PropertyHint.MultilineText)] public string TestInput { get; set; }
    [Export] public int ExpectOutput1 { get; set; }
    [Export] public int ExpectOutput2 { get; set; }
    [Export(PropertyHint.MultilineText)] public string PuzzleInput { get; set; }

    protected abstract int DayNumber { get; }

    public override void _Ready()
    {
        var testOutput1 = Part1(TestInput);
        if (testOutput1 != ExpectOutput1)
        {
            GetNode<Control>("%Part1Error").Show();
            GD.PushError($"Day {DayNumber} Part 1: Expect '{ExpectOutput1}', actual '{testOutput1}'");
            return;
        }

        GetNode<Control>("%Part1OK").Show();

        var realOutput1 = Part1(PuzzleInput);
        GetNode<Label>("%Part1Output").Text = $"{realOutput1}";

        var testOutput2 = Part2(TestInput);
        if (testOutput2 != ExpectOutput2)
        {
            GetNode<Control>("%Part2Error").Show();
            GD.PushError($"Day {DayNumber} Part 2: Expect '{ExpectOutput1}', actual '{testOutput1}'");
            return;
        }

        GetNode<Control>("%Part2OK").Show();

        var realOutput2 = Part2(PuzzleInput);
        GetNode<Label>("%Part2Output").Text = $"{realOutput2}";
    }

    protected abstract int Part1(string input);
    protected abstract int Part2(string input);
}