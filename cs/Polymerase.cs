using Godot;
using System;
using pcrgd.cs;

public partial class Polymerase : PathFollow3D {
	
	public bool isReverse;
	private DNAString top;
	
	public void SpawnAt(int offset, DNAString _top, bool _reverse) {
		isReverse = _reverse;
		top = _top;

		this.GlobalPosition = new Vector3(GD.RandRange(-50, 50), GD.RandRange(-50, 50), GD.RandRange(-50, 50));

		Vector3 targetPos = top.GlobalPosition - new Vector3(0f, 0f, top.GetPathOffset(offset));
		
		Tween t1 = GetTree().CreateTween();
		t1.TweenProperty(this, "position",  targetPos, 5f * DNAManager.timeout_multi);
		t1.Finished += () => {
			this.GetParent().RemoveChild(this);
			top.AddChild(this);
			this.Progress = top.GetPathOffset(offset);
		};
		
	}
	
	public void Move(int _target) {
		float targetProgress = top.GetPathOffset(_target);
		
		Tween t1 = GetTree().CreateTween();
		t1.TweenProperty(this, "progress",  targetProgress, 10f * DNAManager.timeout_multi);
	}

	public async void Despawn() {
		Tween t1 = GetTree().CreateTween();
		t1.TweenProperty(this, "progress",  isReverse ? -1f : 400f, 3f * DNAManager.timeout_multi);
		t1.Finished += () => {
			this.QueueFree();
		};
	}
	
}
