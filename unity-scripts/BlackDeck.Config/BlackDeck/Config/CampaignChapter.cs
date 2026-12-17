using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "Chapter", menuName = "ScriptableObject/Campaign/Chapter", order = 41)]
internal class CampaignChapter : BaseConfig, IConfigCampaignChapter
{
	[SerializeField]
	[Header("Chapter")]
	private bool complete;

	[Space]
	[SerializeField]
	private string background;

	[SerializeField]
	private string imageMapID;

	[SerializeField]
	private string chapterBannerID;

	[Space]
	[SerializeField]
	private List<int> levelsID;

	public bool Complete => false;

	public string Background => null;

	public string ImageID => null;

	public string ChapterBannerID => null;

	public IReadOnlyList<int> GetLevelsID => null;
}
