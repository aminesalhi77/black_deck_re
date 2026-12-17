using UnityEngine;

namespace BlackDeck.UI;

public class GuildBossFrameCard : BaseElement
{
	[SerializeField]
	private DefaultButton button;

	[SerializeField]
	private Transform bossCardRoot;

	private SpineAnimationCard _card;

	private bool _isTapped;

	private IConfigGuildBoss _bossConfig;

	private IConfigGuildBossDifficulty _bossDifficultyConfig;

	public SpineAnimationCard Card => null;

	public void Setup(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty bossDifficultyConfig, bool isTapped = true)
	{
	}

	public override void ResetElement()
	{
	}

	public void OnTap()
	{
	}

	private void OpenInfoPopUp()
	{
	}
}
