namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class Tribe : ITribe
{
	private readonly ConfigTribe _configTribe; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <TribeId>k__BackingField; //Field offset: 0x18

	public override string Icon
	{
		 get { } //Length: 28
	}

	public override string Tag
	{
		 get { } //Length: 28
	}

	public override int TribeId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Tribe(int id, ConfigTribe configTribe) { }

	public override string get_Icon() { }

	public override string get_Tag() { }

	[CompilerGenerated]
	public override int get_TribeId() { }

}

