using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "DungeonChapter", menuName = "ScriptableObject/Dungeons/Chapter", order = 41)]
internal class DungeonChapter : CampaignChapter, IConfigDungeonChapter, IConfigCampaignChapter
{
	[Space]
	[SerializeField]
	private string id;

	[SerializeField]
	private string mapIconId;

	[SerializeField]
	private Color mapIconColor;

	[SerializeField]
	internal string hubId;

	[SerializeField]
	internal List<string> cardTags;

	[SerializeField]
	internal ConfigEnums.ResourceType energy;

	public string Id => null;

	public string MapIconId => null;

	public Color MapIconColor => default;

	public string HubId => null;

	public IReadOnlyList<string> CardTags => null;

	public ConfigEnums.ResourceType Energy => ConfigEnums.ResourceType.Experience;
}
