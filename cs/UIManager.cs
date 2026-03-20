using Godot;
using System;
using pcrgd.cs;

public partial class UIManager : Control {
	
	[Export] public Button button_next_stage;
	[Export] public Label label_temperature, label_phase;
	[Export] public ProgressBar progressbar_temperature;
	[Export] public Slider slider_speed;
	private float target_temperature;
	
	public override void _Ready() {
		button_next_stage.Pressed += Button_NextStage;
		slider_speed.ValueChanged += Slider_SpeedChanged;
	}

	public void SetTemperature(float _temp) {
		target_temperature = _temp;
	}

	public override void _Process(double delta) {
		if (Math.Abs(progressbar_temperature.Value - target_temperature) > 0.01) {
			progressbar_temperature.Value = Mathf.Lerp(progressbar_temperature.Value, target_temperature, delta * 1.25f * (1.0f / DNAManager.timeout_multi));
			label_temperature.Text = $"Temperatur: {progressbar_temperature.Value:0}°C";
		}
	}

	public void Button_NextStage() {
		DNAManager.Instance.NextStage();
	}
	
	private void Slider_SpeedChanged(double _value) {
		//Slider is 0.0 - 10.0, convert to 0.1 to 2.0
		float spdMulti = (float)_value;
		float final = 2.0f - spdMulti * 0.19f;
		DNAManager.timeout_multi = final;
		GD.Print("NewSpeed: " + final);
	}

	public void SetPhaseName(string _name) {
		label_phase.Text = _name;
	}
}
