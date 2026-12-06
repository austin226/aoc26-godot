using Godot;

namespace aoc26godot;

[GlobalClass]
public partial class TestInput : Resource
{
    [Export(PropertyHint.MultilineText)] public string Input { get; set; }
    [Export] public int ExpectedOutput { get; set; }
}