using Godot;

namespace aoc26godot;

public abstract partial class Day : HBoxContainer
{
    [Export] public TestInput[] TestInput1 { get; set; }
    [Export] public TestInput[] TestInput2 { get; set; }
    [Export] public PuzzleInput PuzzleInput { get; set; }

    protected abstract int DayNumber { get; }

    public override void _Ready()
    {
        TryPart1();
        TryPart2();
    }

    private void TryPart1()
    {
        if (TestInput1 == null) return;

        foreach (var input in TestInput1)
        {
            var testOutput1 = Part1(input.Input);
            if (testOutput1 == input.ExpectedOutput) continue;

            GetNode<Control>("%Part1Error").Show();
            GD.PushError($"Day {DayNumber} Part 1: Expect '{input.ExpectedOutput}', actual '{testOutput1}'");
            return;
        }

        GetNode<Control>("%Part1OK").Show();

        var realOutput1 = Part1(PuzzleInput.Input);
        GetNode<Label>("%Part1Output").Text = $"{realOutput1}";
    }

    private void TryPart2()
    {
        if (TestInput2 == null) return;

        foreach (var input in TestInput2)
        {
            var testOutput2 = Part2(input.Input);
            if (testOutput2 == input.ExpectedOutput) continue;

            GetNode<Control>("%Part2Error").Show();
            GD.PushError($"Day {DayNumber} Part 2: Expect '{input.ExpectedOutput}', actual '{testOutput2}'");
            return;
        }

        GetNode<Control>("%Part2OK").Show();

        var realOutput2 = Part2(PuzzleInput.Input);
        GetNode<Label>("%Part2Output").Text = $"{realOutput2}";
    }

    protected abstract int Part1(string input);
    protected abstract int Part2(string input);
}