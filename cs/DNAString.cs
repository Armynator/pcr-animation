using Godot;

namespace pcrgd.cs;

public partial class DNAString : Path3D {

	public const float spacing = 4.0f;
	
	//RTL strings are rotated (don't invert scale to avoid other bugs)
	[Export]
	public bool leftDir;

	[Export]
	public bool isPrimer;

	public DNABase[] Bases => bases;
	private DNABase[] bases;

	public override void _Ready() {
		float length = this.Curve.GetBakedLength();
		int count = Mathf.FloorToInt(length / spacing);
		bases = new DNABase[count];
	}

	public void SpawnRandom() {
		char[] randomChars = ['a', 't', 'g', 'c'];
		for (int i = 0; i < bases.Length; i++) {
			if (bases[i] != null) {
				bases[i].QueueFree();
			}
			char baseChar = randomChars[GD.RandRange(0, randomChars.Length-1)];
			var prefab = GetBaseScene(baseChar);
			var spwned = prefab.Instantiate<DNABase>();
			this.AddChild(spwned);

			spwned.Progress = i * spacing;
			bases[i] = spwned;
		}
	}

	public void SpawnComplementary(DNAString other) {
		for (int i = 0; i < bases.Length; i++) {
			SpawnComplementaryAt(i, other);
		}
	}
	
	public void SpawnPrimer(int offset, DNAString other) {
		for (int i = offset; i < offset + 6; i++) {
			if (bases[i] != null) {
				bases[i].QueueFree();
			}
			char baseChar = GetComplement(other.Bases[i].GetBaseTypeAsChar());
			
			var prefab = GetBaseScene(baseChar);
			var spwned = prefab.Instantiate<DNABase>();
			this.AddChild(spwned);

			spwned.Progress = i * spacing;
			bases[i] = spwned;
		}
	}

	public void SpawnComplementaryAt(int offset, DNAString other) {
		if (bases[offset] != null) {
			bases[offset].QueueFree();
		}
		char baseChar = GetComplement(other.Bases[offset].GetBaseTypeAsChar());
		var prefab = GetBaseScene(baseChar);
		var spwned = prefab.Instantiate<DNABase>();
		this.AddChild(spwned);
		spwned.Progress = offset * spacing;
		bases[offset] = spwned;
	}
	
	public PackedScene GetBaseScene(char b) {
		return GD.Load<PackedScene>("res://models/base/prefab/base_"+b+".tscn");
	}
	
	private char GetComplement(char b) {
		return b switch {
			'a' => 't',
			't' => 'a',
			'g' => 'c',
			'c' => 'g',
			_ => 'a'
		};
	}

	public float GetPathOffset(int pos) {
		return pos * spacing;
	}
	
}