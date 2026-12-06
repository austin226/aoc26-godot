using Godot;

namespace aoc26godot;

[GlobalClass]
public partial class PuzzleInput : Resource
{
    [Export(PropertyHint.MultilineText)] public string Input { get; set; }
}