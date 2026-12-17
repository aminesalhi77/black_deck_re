using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildWarMVP : BaseElement
{
	[SerializeField]
	private UserIcon userIcon;

	[SerializeField]
	private TMP_Text userNameText;

	[SerializeField]
	private EffectGradientText userNameEffect;

	private IFeatureGuilds _featureGuilds;

	private NetworkGuildWarChampion _champion;

	public override void OnCreate()
	{
	}

	public void Setup(NetworkGuildWarChampion champion)
	{
	}

	public override void ResetElement()
	{
	}

	public void OnTap(bool isAttack)
	{
	}
}
