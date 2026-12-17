using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck.Data;

public class GuildWarDayliReward : IGuildWarDayliReward
{
	[JsonProperty("war_id")]
	public string WarId { get; }

	[JsonProperty("mvp_defense_loot")]
	public IReadOnlyList<IDataModelItem> MvpDefenseLoot { get; }

	[JsonProperty("mvp_attack_loot")]
	public IReadOnlyList<IDataModelItem> MvpAttackLoot { get; }

	[JsonProperty("loot")]
	public IReadOnlyList<IDataModelItem> Loot { get; }

	public GuildWarDayliReward()
	{
	}

	public GuildWarDayliReward(string warId, IReadOnlyList<IDataModelItem> mvpDefenseLoot, IReadOnlyList<IDataModelItem> mvpAttackLoot, IReadOnlyList<IDataModelItem> loot)
	{
	}
}
