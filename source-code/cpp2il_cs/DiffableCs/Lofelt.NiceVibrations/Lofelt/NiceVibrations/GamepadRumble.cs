namespace Lofelt.NiceVibrations;

[Nullable(0)]
[NullableContext(1)]
public struct GamepadRumble
{
	[SerializeField]
	public Int32[] durationsMs; //Field offset: 0x0
	[SerializeField]
	public int totalDurationMs; //Field offset: 0x8
	[SerializeField]
	public Single[] lowFrequencyMotorSpeeds; //Field offset: 0x10
	[SerializeField]
	public Single[] highFrequencyMotorSpeeds; //Field offset: 0x18

	public bool IsValid() { }

}

