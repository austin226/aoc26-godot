using Godot;

namespace aoc26godot;

public abstract partial class Day : HBoxContainer
{
    [Export] public TestInput TestInput1 { get; set; }
    [Export] public TestInput TestInput2 { get; set; }
    [Export(PropertyHint.MultilineText)] public string PuzzleInput { get; set; }

    protected abstract int DayNumber { get; }

    public override void _Ready()
    {
        var testOutput1 = Part1(TestInput1.Input);
        if (testOutput1 != TestInput1.ExpectedOutput)
        {
            GetNode<Control>("%Part1Error").Show();
            GD.PushError($"Day {DayNumber} Part 1: Expect '{TestInput1.ExpectedOutput}', actual '{testOutput1}'");
            return;
        }

        GetNode<Control>("%Part1OK").Show();

        var realOutput1 = Part1(PuzzleInput);
        GetNode<Label>("%Part1Output").Text = $"{realOutput1}";

        var testOutput2 = Part2(TestInput2.Input);
        if (testOutput2 != TestInput2.ExpectedOutput)
        {
            GetNode<Control>("%Part2Error").Show();
            GD.PushError($"Day {DayNumber} Part 2: Expect '{TestInput2.ExpectedOutput}', actual '{testOutput2}'");
            return;
        }

        GetNode<Control>("%Part2OK").Show();

        var realOutput2 = Part2(PuzzleInput);
        GetNode<Label>("%Part2Output").Text = $"{realOutput2}";
    }

    protected abstract int Part1(string input);
    protected abstract int Part2(string input);
}