using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildWarChampionUserPanel : PoolElement
{
	[SerializeField]
	private UserIcon userIcon;

	[SerializeField]
	private TMP_Text userName;

	[SerializeField]
	private EffectGradientText userNameEffect;

	[SerializeField]
	private DefaultButton userButton;

	[Space]
	[SerializeField]
	private GameObject checkBoxState;

	[SerializeField]
	private GameObject checkBoxIcon;

	[SerializeField]
	private GameObject checkBoxActiveState;

	[SerializeField]
	private GameObject checkBoxDisableState;

	[SerializeField]
	[Space]
	private GuildWarAmountPanel attackAmountPanel;

	[SerializeField]
	private GuildWarAmountPanel decksAmountPanel;

	[SerializeField]
	private List<GuildWarDeckPositionPoint> deckPoints;

	[SerializeField]
	private GuildWarAmountPanel powersAmountPanel;

	[SerializeField]
	[Space]
	private GameObject userHighlightState;

	[SerializeField]
	private GameObject selectableHighlightState;

	private IFeatureGuilds _featureGuilds;

	private IFeatureGuildWar _featureGuildWar;

	private GuildWarChampionsPopUpDynamicController _controller;

	private bool _isCheckBoxSelected;

	private bool _isCheckBoxActiveState;

	private bool IsCheckBoxSelected
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	private bool IsCheckBoxActive
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public override void OnCreate()
	{
	}

	public void Setup(GuildWarChampionsPopUpDynamicController controller)
	{
	}

	public void OnUserClick()
	{
	}

	public void OnCheckBoxClick()
	{
	}

	public override void ResetElement()
	{
	}
}
