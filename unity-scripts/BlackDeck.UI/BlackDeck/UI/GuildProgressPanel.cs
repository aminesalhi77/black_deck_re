using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class GuildProgressPanel : BaseElement
{
	[SerializeField]
	private TMP_Text levelText;

	[SerializeField]
	[Space]
	private TMP_Text progressBarText;

	[SerializeField]
	private Slider progressBarSlider;

	[SerializeField]
	private GameObject progressBarState;

	[SerializeField]
	private DefaultButton button;

	private IFeatureGuilds _featureGuilds;

	public void Setup(NetworkGuildInfo guildInfo)
	{
	}

	public void OpenGuildProgressOnClick()
	{
	}
}
