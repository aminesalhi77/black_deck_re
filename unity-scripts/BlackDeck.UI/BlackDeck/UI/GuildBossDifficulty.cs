using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildBossDifficulty : BaseElement
{
	[SerializeField]
	private DownloadImage difficultyIcon;

	[SerializeField]
	private TMP_Text difficultyText;

	public void Setup(IConfigGuildBossDifficulty bossDifficultyConfig)
	{
	}

	public override void ResetElement()
	{
	}
}
