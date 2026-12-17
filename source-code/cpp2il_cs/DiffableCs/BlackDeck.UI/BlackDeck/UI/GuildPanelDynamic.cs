namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildPanelDynamic : ICustomCellSize, IEquatable<GuildPanelDynamic>
{
	[CompilerGenerated]
	private readonly NetworkGuildInfo <GuildInfo>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <IsLoading>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly float <CellSize>k__BackingField; //Field offset: 0x1C

	public override float CellSize
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public NetworkGuildInfo GuildInfo
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsLoading
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public GuildPanelDynamic(NetworkGuildInfo guildInfo, bool isLoading = false) { }

	public override bool Equals(GuildPanelDynamic other) { }

	[CompilerGenerated]
	public override float get_CellSize() { }

	[CompilerGenerated]
	public NetworkGuildInfo get_GuildInfo() { }

	[CompilerGenerated]
	public bool get_IsLoading() { }

}

