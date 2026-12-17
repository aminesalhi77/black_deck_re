using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "Campaign", menuName = "ScriptableObject/Campaign/CampaignConfig", order = 40)]
internal class CampaignConfig : BaseConfig, IConfigCampaign, IAutoConfigurable
{
	[Header("Chapters")]
	[SerializeField]
	private bool onlyNextVictoryBtn;

	[SerializeField]
	private List<CampaignChapter> chapters;

	[SerializeField]
	[HideInInspector]
	private List<Vector2> chaptersPositions;

	[SerializeField]
	[HideInInspector]
	private List<ListVector2> dotsPositions;

	[SerializeField]
	[Header("Loot")]
	private List<DataLootStages> items;

	[SerializeField]
	[Header("Stages")]
	private List<CampaignStages> campaignStages;

	private readonly List<Dictionary<int, IConfigCampaignStage>> _stagesById;

	public bool OnlyNextVictoryBtn => false;

	public IReadOnlyList<IConfigCampaignChapter> GetChapters => null;

	public IReadOnlyList<Vector2> GetChaptersPositions => null;

	public IReadOnlyList<ListVector2> GetDotsPositions => null;

	public IReadOnlyList<ICampaignStages> GetCampaignStages => null;

	public IReadOnlyList<IDataLootStages> Items => null;

	public int Difficulty => 0;

	private void DifficultClamp(ref int difficultClamp)
	{
	}

	public virtual void Init()
	{
	}

	public IConfigCampaignChapter GetChapter(int num)
	{
		return null;
	}

	public IConfigCampaignStage GetStageData(int id, int difficult = -1)
	{
		return null;
	}

	public IConfigCampaignStage GetStage(int episodeNum, int id, int difficult = -1)
	{
		return null;
	}

	public IReadOnlyList<IConfigCampaignStage> GetStages(int difficult = -1)
	{
		return null;
	}

	public int DifficultyByStage(IConfigCampaignStage stage)
	{
		return 0;
	}

	public void UpdateConfig(bool strict)
	{
	}
}
