using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class DamagePlayerInfo : PoolElement
{
	[SerializeField]
	private PositionIcon positionIcon;

	[SerializeField]
	private UserIcon icon;

	[SerializeField]
	private TMP_Text nameText;

	[SerializeField]
	private TMP_Text countText;

	[SerializeField]
	private TMP_Text damageText;

	[SerializeField]
	private GameObject highlightState;

	[SerializeField]
	private EffectGradientText nameGoldEffect;

	private IFeatureGuilds _featureGuilds;

	private IFeatureArena _featureArena;

	private NetworkUserInfo _playerInfo;

	public override void OnCreate()
	{
	}

	public void Setup(NetworkUserInfo playerInfo, UserDamageInfo damageInfo, int index)
	{
	}

	public override void ResetElement()
	{
	}

	public void OnTap()
	{
	}
}
