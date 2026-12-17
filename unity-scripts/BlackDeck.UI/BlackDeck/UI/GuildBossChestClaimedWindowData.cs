using System.Collections.Generic;

namespace BlackDeck.UI;

public class GuildBossChestClaimedWindowData : GuildBossDifficultyWindowData
{
	public int Score;

	public string PackageId;

	public bool IsDouble;

	public IReadOnlyList<IDataModelItem> Rewards;
}
