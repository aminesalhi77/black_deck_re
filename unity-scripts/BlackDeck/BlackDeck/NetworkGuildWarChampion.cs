using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkGuildWarChampion
{
	[JsonProperty("champion_id")]
	private string championId;

	[JsonProperty("user_id")]
	private string userId;

	[JsonProperty("guild_id")]
	private string guildId;

	[JsonProperty("war_id")]
	private string warId;

	[JsonProperty("user_meta")]
	private string userMeta;

	[JsonProperty("attacks")]
	private int attacks;

	[JsonProperty("active")]
	private bool active;

	[JsonProperty("position_0")]
	private int position0;

	[JsonProperty("position_1")]
	private int position1;

	[JsonProperty("position_2")]
	private int position2;

	[JsonProperty("position_god_0")]
	private int positionGod0;

	[JsonProperty("defend_deck_id_0")]
	private string defendDeckId0;

	[JsonProperty("defend_deck_id_1")]
	private string defendDeckId1;

	[JsonProperty("defend_deck_id_2")]
	private string defendDeckId2;

	[JsonProperty("defend_god_deck_id_0")]
	private string defendGodDeckId0;

	[JsonProperty("attack_deck_id_0")]
	private string attackDeckId0;

	[JsonProperty("attack_deck_id_1")]
	private string attackDeckId1;

	[JsonProperty("attack_deck_id_2")]
	private string attackDeckId2;

	[JsonProperty("attack_god_deck_id_0")]
	private string attackGodDeckId0;

	[JsonProperty("attack_god_deck_id_1")]
	private string attackGodDeckId1;

	[JsonProperty("attack_god_deck_id_2")]
	private string attackGodDeckId2;

	[JsonIgnore]
	private NetworkUserInfo _userInfo;

	[JsonIgnore]
	public string ChampionId => null;

	[JsonIgnore]
	public string UserId => null;

	[JsonIgnore]
	public string GuildId => null;

	[JsonIgnore]
	public string WarId => null;

	[JsonIgnore]
	public int Attacks => 0;

	[JsonIgnore]
	public bool Active => false;

	[JsonIgnore]
	public NetworkUserInfo UserInfo => null;

	[JsonIgnore]
	public int ActivePositionsAmount => 0;

	[JsonIgnore]
	public string DefendDeckId0 => null;

	[JsonIgnore]
	public string DefendDeckId1 => null;

	[JsonIgnore]
	public string DefendDeckId2 => null;

	[JsonIgnore]
	public string DefendGodDeckId0 => null;

	[JsonIgnore]
	public string AttackDeckId0 => null;

	[JsonIgnore]
	public string AttackDeckId1 => null;

	[JsonIgnore]
	public string AttackDeckId2 => null;

	[JsonIgnore]
	public string AttackGodDeckId0 => null;

	[JsonIgnore]
	public string AttackGodDeckId1 => null;

	[JsonIgnore]
	public string AttackGodDeckId2 => null;

	[JsonIgnore]
	public int Position0 => 0;

	[JsonIgnore]
	public int Position1 => 0;

	[JsonIgnore]
	public int Position2 => 0;

	[JsonIgnore]
	public int PositionGod0 => 0;

	[JsonIgnore]
	public int Slot0 => 0;

	[JsonIgnore]
	public int Slot1 => 0;

	[JsonIgnore]
	public int Slot2 => 0;

	[JsonIgnore]
	public int SlotGod0 => 0;

	[JsonIgnore]
	public ConfigEnums.GuildWarPosition WarPosition0 => ConfigEnums.GuildWarPosition.None;

	[JsonIgnore]
	public ConfigEnums.GuildWarPosition WarPosition1 => ConfigEnums.GuildWarPosition.None;

	[JsonIgnore]
	public ConfigEnums.GuildWarPosition WarPosition2 => ConfigEnums.GuildWarPosition.None;

	[JsonIgnore]
	public ConfigEnums.GuildWarPosition WarPositionGod0 => ConfigEnums.GuildWarPosition.None;

	[JsonIgnore]
	public bool IsFake { get; }

	[JsonConstructor]
	public NetworkGuildWarChampion()
	{
	}

	public NetworkGuildWarChampion(string userId, string guildId, NetworkUserInfo userInfo, bool isFake)
	{
	}

	public NetworkGuildWarChampion(NetworkGuildWarChampion other)
	{
	}

	public string GetDeckId(int index, bool isAttack, bool isGods)
	{
		return null;
	}

	public int GetDeckPanelIndex(string deckId, bool isAttack)
	{
		return 0;
	}

	public void UpdateChampion(NetworkGuildWarChampion other)
	{
	}

	public override bool Equals(object obj)
	{
		return false;
	}
}
