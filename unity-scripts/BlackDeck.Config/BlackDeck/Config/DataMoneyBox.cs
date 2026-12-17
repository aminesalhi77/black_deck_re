using UnityEngine;

namespace BlackDeck.Config;

public class DataMoneyBox : IDataMoneyBox
{
	[SerializeField]
	internal string id;

	[SerializeField]
	internal int startValue;

	[SerializeField]
	internal int capacity;

	[SerializeField]
	internal float campaignReward;

	[SerializeField]
	internal float towerReward;

	[SerializeField]
	internal float dungeonReward;

	[SerializeField]
	internal float arenaReward;

	public string Id => null;

	public int StartValue => 0;

	public int Capacity => 0;

	public float CampaignReward => 0f;

	public float TowerReward => 0f;

	public float DungeonReward => 0f;

	public float ArenaReward => 0f;
}
