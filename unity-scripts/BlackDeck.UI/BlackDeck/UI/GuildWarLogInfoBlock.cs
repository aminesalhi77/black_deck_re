using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildWarLogInfoBlock : BaseElement
{
	[SerializeField]
	private GameObject userState;

	[SerializeField]
	private UserIcon userIcon;

	[SerializeField]
	private TMP_Text userNameText;

	[SerializeField]
	private EffectGradientText userNameEffect;

	[Space]
	[SerializeField]
	private TMP_Text userDpText;

	[SerializeField]
	private GameObject userDpPanel;

	[SerializeField]
	[Space]
	private TMP_Text altarHealthText;

	[SerializeField]
	private GameObject altarHealthPanel;

	[Space]
	[SerializeField]
	private GameObject emptyState;

	private IFeatureGuilds _featureGuilds;

	private NetworkGuildWarChampion _champion;

	private string _deckId;

	private bool _isAttackDeck;

	private const string LeftDpFormat = "<color=#ffd1d1>{0}";

	public override void OnCreate()
	{
	}

	public void SetupEmpty()
	{
	}

	public void SetupAttackerUser(NetworkGuildWarAction action)
	{
	}

	public void SetupDefenderUser(NetworkGuildWarAction action)
	{
	}

	public void OnUserIconTap()
	{
	}

	public override void ResetElement()
	{
	}

	private void SetupUserPanel()
	{
	}
}
