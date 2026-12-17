using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildWarPreBattleEnemyInfo : BaseElement
{
	[SerializeField]
	private DownloadImage userIcon;

	[SerializeField]
	private TMP_Text userName;

	[SerializeField]
	private EffectGradientText userNameEffect;

	[SerializeField]
	private TMP_Text userPower;

	[SerializeField]
	private RectTransform userPowerPanelRect;

	private IFeatureGuilds _featureGuilds;

	private IFeatureGuildWar _featureGuildWar;

	private NetworkUserInfo _userInfo;

	private string _warId;

	private int _deckIndex;

	public override void OnCreate()
	{
	}

	public void Setup(NetworkUserInfo userInfo, string warId, int deckIndex, BigNumber currentDP, BigNumber maxDP)
	{
	}

	public void Setup(NetworkUserInfo userInfo, string warId, int deckIndex, BigNumber maxDP)
	{
	}

	private void Setup(NetworkUserInfo userInfo, string warId, int deckIndex)
	{
	}

	public override void ResetElement()
	{
	}

	public void OnTap()
	{
	}

	public void OnEnemyDeckpowerTap()
	{
	}
}
