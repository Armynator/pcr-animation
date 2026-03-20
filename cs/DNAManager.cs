using System.Collections.Generic;
using Godot;

namespace pcrgd.cs;

public partial class DNAManager : Node3D {
	
	const float baseDistance = 4.25f;
	public static float timeout_multi = 1.0f;
	
	public static DNAManager Instance { get; private set; }
	
	[Export] public UIManager UiManager;
	
	public enum PCRStage {
		WARTE,
		OEFFNEN,
		GEOEFFNET,
		ANNEALING,
		ANNEALED,
		ELONGATION,
		ELONGATED,
		RESET
	}

	[Export]
	public PCRStage Stage;
	[Export]
	public PackedScene baseStringPrefab, polymerasePrefab;
	
	private DNAString[] dnaStringArray;
	
	public List<Polymerase> polymeraseList = new List<Polymerase>();
	
	public override void _EnterTree() {
		Instance = this;
	}

	public override void _Ready() {
		//Top, Bot, PrimerTop, PrimerBot
		dnaStringArray = new DNAString[4];
		
		dnaStringArray[0] = baseStringPrefab.Instantiate<DNAString>();
		this.AddChild(dnaStringArray[0]);
		dnaStringArray[0].Position = new Vector3(0f, baseDistance, 0f);
		
		dnaStringArray[1] = baseStringPrefab.Instantiate<DNAString>();
		dnaStringArray[1].leftDir = true;
		this.AddChild(dnaStringArray[1]);
		dnaStringArray[1].Position = new Vector3(0f, -baseDistance, 0f);
		dnaStringArray[1].RotationDegrees = new Vector3(0f, 0f, -180f);
		
		Stage = PCRStage.WARTE;
		
		dnaStringArray[0].SpawnRandom();
		dnaStringArray[1].SpawnComplementary(dnaStringArray[0]);
		
		UiManager.SetTemperature(20);
	}

	public void NextStage() {
		PCRStage targetStage = Stage + 1;
		if (targetStage > PCRStage.RESET) {
			targetStage = PCRStage.WARTE;
		}
		UiManager.button_next_stage.Disabled = true;
		UiManager.slider_speed.Editable = false;
		SetStage(targetStage);
	}
	
	public async void SetStage(PCRStage stage) {
		Stage = stage;
		GD.Print("Current stage: " + Stage);
		UiManager.SetPhaseName(Stage.ToString());
		
		const float openDistance = 20f;
		const float primerStringOffset = openDistance - 8.5f;
		if (stage == PCRStage.OEFFNEN) {
			UiManager.SetTemperature(95);
			
			await ToSignal(GetTree().CreateTimer(4 * timeout_multi), "timeout");
			
			Tween t1 = GetTree().CreateTween();
			t1.TweenProperty(dnaStringArray[0], "position", new Vector3(0f, openDistance, 0f), 5f * timeout_multi);
			Tween t2 = GetTree().CreateTween();
			t2.TweenProperty(dnaStringArray[1], "position", new Vector3(0f, -openDistance, 0f), 5f * timeout_multi);
			t1.Finished += () => {
				SetStage(PCRStage.GEOEFFNET);
				UiManager.button_next_stage.Disabled = false;
				UiManager.slider_speed.Editable = true;
			};
		}
		if (stage == PCRStage.ANNEALING) {
			UiManager.SetTemperature(60);
			
			//Spawn primers, move them to correct position with tween
			dnaStringArray[2] = baseStringPrefab.Instantiate<DNAString>();
			this.AddChild(dnaStringArray[2]);
			dnaStringArray[2].Position = new Vector3(0f, primerStringOffset, 0f);
			dnaStringArray[2].RotationDegrees = new Vector3((float)GD.RandRange(0, 360),  (float)GD.RandRange(0, 360), (float)GD.RandRange(0, 360));
			dnaStringArray[2].leftDir = true;
			//dnaStringArray[2].SpawnComplementary(dnaStringArray[0]);
			dnaStringArray[2].SpawnPrimer(24, dnaStringArray[0]);
			
			dnaStringArray[3] = baseStringPrefab.Instantiate<DNAString>();
			this.AddChild(dnaStringArray[3]);
			dnaStringArray[3].Position = new Vector3(0f, -primerStringOffset, 0f);
			dnaStringArray[3].RotationDegrees = new Vector3((float)GD.RandRange(0, 360),  (float)GD.RandRange(0, 360), (float)GD.RandRange(0, 360));
			dnaStringArray[3].SpawnPrimer(48, dnaStringArray[1]);
			
			dnaStringArray[2].Position = new Vector3((float)GD.RandRange(-5.0, 5.0), primerStringOffset + (float)GD.RandRange(1.1, 4.4), 0f + (float)GD.RandRange(-3.0, 3.0));
			dnaStringArray[3].Position = new Vector3((float)GD.RandRange(-5.0, 5.0), primerStringOffset + (float)GD.RandRange(-4.4, -1.1), 0f + (float)GD.RandRange(-3.0, 3.0));
			
			Tween t1 = GetTree().CreateTween();
			t1.SetParallel(true);
			t1.TweenProperty(dnaStringArray[2], "position",  new Vector3(0f, primerStringOffset, 0f), 5f * timeout_multi);
			t1.TweenProperty(dnaStringArray[2], "rotation_degrees", new Vector3(0f, 0f, -180f), 5f * timeout_multi);
			Tween t2 = GetTree().CreateTween();
			t2.SetParallel(true);
			t2.TweenProperty(dnaStringArray[3], "position", new Vector3(0f, -primerStringOffset, 0f), 5f * timeout_multi);
			t2.TweenProperty(dnaStringArray[3], "rotation_degrees", new Vector3(0f, 0f, 0f), 5f * timeout_multi);
			
			t1.Finished += () => {
				SetStage(PCRStage.ANNEALED);
				UiManager.button_next_stage.Disabled = false;
				UiManager.slider_speed.Editable = true;
			};
		}
		if (stage == PCRStage.ELONGATION) {
			UiManager.SetTemperature(71);
			await ToSignal(GetTree().CreateTimer(3f * timeout_multi), "timeout");
			
			Polymerase p1 = polymerasePrefab.Instantiate<Polymerase>();
			this.AddChild(p1);
			p1.SpawnAt(30, dnaStringArray[2], false);
			polymeraseList.Add(p1);
			
			Polymerase p2 = polymerasePrefab.Instantiate<Polymerase>();
			this.AddChild(p2);
			p2.SpawnAt(48, dnaStringArray[3], true);
			polymeraseList.Add(p2);
			
			await ToSignal(GetTree().CreateTimer(7f * timeout_multi), "timeout");
			p1.Move(54);
			p2.Move(24);
			
			for (int i = 0; i < 24; i++) {
				await ToSignal(GetTree().CreateTimer((10f / (24f)) * timeout_multi), "timeout");
				dnaStringArray[2].SpawnComplementaryAt(30 + i, dnaStringArray[0]);
				dnaStringArray[3].SpawnComplementaryAt(47 - i, dnaStringArray[1]);
			}
			
			await ToSignal(GetTree().CreateTimer(2f * timeout_multi), "timeout");
			foreach (Polymerase p in polymeraseList) {
				p.Despawn();
			}
			await ToSignal(GetTree().CreateTimer(4f * timeout_multi), "timeout");
			polymeraseList.Clear();
			
			SetStage(PCRStage.ELONGATED);
			UiManager.button_next_stage.Disabled = false;
			UiManager.slider_speed.Editable = true;
		}
		if (stage == PCRStage.RESET) {
			Tween t1 = GetTree().CreateTween();
			t1.SetParallel(true);
			t1.TweenProperty(dnaStringArray[0], "global_position", new Vector3(0f, baseDistance, 0f), 5f * timeout_multi);
			t1.TweenProperty(dnaStringArray[2], "global_position", new Vector3(0f, -baseDistance, 0f), 5f * timeout_multi);
			
			t1.TweenProperty(dnaStringArray[1], "global_position", new Vector3(0f, -60f - baseDistance, 0f), 5f * timeout_multi);
			t1.TweenProperty(dnaStringArray[3], "global_position", new Vector3(0f, -60f + baseDistance, 0f), 5f * timeout_multi);
			
			t1.Finished += () => {
				var newBot = dnaStringArray[2];
				
				dnaStringArray[1].QueueFree();
				dnaStringArray[1] = null;
				dnaStringArray[3].QueueFree();
				dnaStringArray[3] = null;
				
				dnaStringArray[1] = newBot;
				
				SetStage(PCRStage.WARTE);
				UiManager.button_next_stage.Disabled = false;
				UiManager.slider_speed.Editable = true;
			};
		}
	}
	
}
