using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildWarTopWarriorPlayerInfo : PoolElement
{
	[SerializeField]
	private PositionIcon positionIcon;

	[SerializeField]
	private UserIcon icon;

	[Space]
	[SerializeField]
	private TMP_Text nameText;

	[SerializeField]
	private EffectGradientText userNameEffect;

	[SerializeField]
	private TMP_Text deckpowerText;

	[SerializeField]
	private TMP_Text deckpowerIconText;

	[SerializeField]
	private TMP_Text damageText;

	[Space]
	[SerializeField]
	private RectTransform deckpowerPanelRect;

	[SerializeField]
	private RectTransform damagePanelRect;

	[Space]
	[SerializeField]
	private GameObject highlightState;

	private IFeatureGuilds _featureGuilds;

	private IFeatureGuildWar _featureGuildWar;

	private IFeatureArena _featureArena;

	private IFeatureCardCollection _featureCardCollection;

	private NetworkGuildWarChampion _champion;

	private bool _isAttack;

	private const string INFO_LOCALIZE_KEY = "Info.Guilds.GuildWar.TopWarriorsPopUp.";

	public override void OnCreate()
	{
	}

	public void Setup(NetworkGuildWarChampion champion, bool isAttack, BigNumber dp, int damage, int index)
	{
	}

	public override void ResetElement()
	{
	}

	public void OnTap()
	{
	}

	public void OnDamageTap()
	{
	}

	public void OnDeckpowerTap()
	{
	}

	private void ShowInfoPopUp(string locKey, RectTransform rect)
	{
	}
}
