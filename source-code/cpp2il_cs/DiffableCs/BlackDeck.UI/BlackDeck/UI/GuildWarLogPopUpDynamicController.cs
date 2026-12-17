namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public sealed class GuildWarLogPopUpDynamicController
{
	[CompilerGenerated]
	private readonly NetworkGuildWarAction <WarAction>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <IsOffence>k__BackingField; //Field offset: 0x18

	public bool IsOffence
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public NetworkGuildWarAction WarAction
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public GuildWarLogPopUpDynamicController(NetworkGuildWarAction warAction, bool isOffence) { }

	[CompilerGenerated]
	public bool get_IsOffence() { }

	[CompilerGenerated]
	public NetworkGuildWarAction get_WarAction() { }

}

