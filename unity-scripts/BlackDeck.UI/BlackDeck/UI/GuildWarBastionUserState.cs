using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildWarBastionUserState : BaseElement
{
	[SerializeField]
	private UserIcon userIcon;

	[Space]
	[SerializeField]
	private TMP_Text userName;

	[SerializeField]
	private EffectGradientText userNameEffect;

	[SerializeField]
	[Space]
	private TMP_Text userDpText;

	[Space]
	[SerializeField]
	private GameObject altarHealthPanel;

	[SerializeField]
	private TMP_Text altarHealthText;

	private IFeatureCardCollection _featureCardCollection;

	private IFeatureGuildWar _featureGuildWar;

	private IFeatureCardsStats _featureCardsStats;

	public override void OnCreate()
	{
	}

	public void Setup(NetworkUserInfo userInfo, bool isGodSlot, bool isDefenderAlive, bool isInFight)
	{
	}

	public void Setup(NetworkUserInfo userInfo, bool isGodSlot)
	{
	}

	public override void ResetElement()
	{
	}

	private void SetupUserPanel(NetworkUserInfo userInfo)
	{
	}

	private void SetupInitialDeckStats(NetworkUserInfo userInfo, bool isGodSlot)
	{
	}
}
