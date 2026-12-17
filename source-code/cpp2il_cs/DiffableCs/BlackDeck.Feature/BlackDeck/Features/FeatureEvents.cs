namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
internal sealed class FeatureEvents : FeatureBase, IFeatureEvents, IFeature
{
	[CompilerGenerated]
	private string <CurrentEvent>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <CurrentEventBattle>k__BackingField; //Field offset: 0x18

	public override string CurrentEvent
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override int CurrentEventBattle
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public FeatureEvents() { }

	[CompilerGenerated]
	public override string get_CurrentEvent() { }

	[CompilerGenerated]
	public override int get_CurrentEventBattle() { }

	[CompilerGenerated]
	public void set_CurrentEvent(string value) { }

	[CompilerGenerated]
	public override void set_CurrentEventBattle(int value) { }

}

