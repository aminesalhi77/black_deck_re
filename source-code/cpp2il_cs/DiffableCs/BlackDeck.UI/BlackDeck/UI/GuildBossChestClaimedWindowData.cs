namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildBossChestClaimedWindowData : GuildBossDifficultyWindowData
{
	public int Score; //Field offset: 0x20
	public string PackageId; //Field offset: 0x28
	public bool IsDouble; //Field offset: 0x30
	public IReadOnlyList<IDataModelItem> Rewards; //Field offset: 0x38

	public GuildBossChestClaimedWindowData() { }

}

