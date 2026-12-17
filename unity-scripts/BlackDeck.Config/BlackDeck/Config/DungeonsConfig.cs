using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "DungeonsConfig", menuName = "ScriptableObject/Dungeons/DungeonsConfig", order = 40)]
internal class DungeonsConfig : CampaignConfig, IConfigDungeons, IConfigCampaign
{
	[Header("Data")]
	[SerializeField]
	internal List<DungeonConfig> dungeonsData;

	[SerializeField]
	private bool isDungeonFactionsLocked;

	private readonly List<Dictionary<int, IConfigCampaignStage>> _stagesById;

	private Dictionary<string, IDungeonConfig> dungeonsDataCache;

	private readonly List<ICampaignStages> _dungeonStages;

	IReadOnlyList<IDungeonConfig> IConfigDungeons.DungeonsData => null;

	public new IReadOnlyList<IConfigDungeonChapter> GetChapters => null;

	public IReadOnlyList<IDungeonConfig> GetDungeonData => null;

	public bool IsDungeonFactionsLocked => false;

	public IDungeonConfig GetDungeonDataById(string id)
	{
		return null;
	}

	public new IConfigDungeonChapter GetChapter(int num)
	{
		return null;
	}

	public override void Init()
	{
	}

	public IConfigCampaignStage GetStageData(int id)
	{
		return null;
	}

	public IConfigCampaignStage GetStage(int episodeNum, int id)
	{
		return null;
	}

	public IReadOnlyList<IConfigCampaignStage> GetStages()
	{
		return null;
	}
}
