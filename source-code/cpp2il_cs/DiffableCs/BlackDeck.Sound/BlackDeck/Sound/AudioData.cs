namespace BlackDeck.Sound;

[Nullable(0)]
[NullableContext(1)]
public class AudioData : IAudioData
{
	[CompilerGenerated]
	private readonly string <AudioName>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly float <Timer>k__BackingField; //Field offset: 0x18

	public override string AudioName
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override float Timer
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public AudioData(string audioName, float timer) { }

	[CompilerGenerated]
	public override string get_AudioName() { }

	[CompilerGenerated]
	public override float get_Timer() { }

}

