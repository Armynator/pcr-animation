using Godot;

namespace pcrgd.cs;

public partial class DNABase : PathFollow3D {

	public enum DNABaseType {
		A, T, G, C, U
	}

	[Export]
	public DNABaseType BaseType;


	public char GetBaseTypeAsChar() {
		switch (BaseType) {
			case DNABaseType.A:
				return 'a';
			case DNABaseType.C:
				return 'c';
			case DNABaseType.G:
				return 'g';
			case DNABaseType.T:
				return 't';
			case DNABaseType.U:
				return 'u';
			default:
				return 'a';
		}
	}
}