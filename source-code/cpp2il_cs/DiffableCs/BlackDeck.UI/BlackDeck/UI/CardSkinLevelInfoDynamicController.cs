namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public sealed class CardSkinLevelInfoDynamicController
{
	[CompilerGenerated]
	private readonly bool <IsOpen>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <IsCurrentLevel>k__BackingField; //Field offset: 0x11
	[CompilerGenerated]
	private readonly IConfigCardSkinStatLevel <StatLevelConfig>k__BackingField; //Field offset: 0x18

	public bool IsCurrentLevel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsOpen
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IConfigCardSkinStatLevel StatLevelConfig
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CardSkinLevelInfoDynamicController(bool isOpen, bool isCurrentLevel, IConfigCardSkinStatLevel statLevelConfig) { }

	[CompilerGenerated]
	public bool get_IsCurrentLevel() { }

	[CompilerGenerated]
	public bool get_IsOpen() { }

	[CompilerGenerated]
	public IConfigCardSkinStatLevel get_StatLevelConfig() { }

}

