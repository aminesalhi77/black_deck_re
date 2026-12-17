using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class BattlePassOfferPanel : BaseOfferPanel
{
	[CompilerGenerated]
	private new Action m_OnCloseOffer;

	[SerializeField]
	private DownloadImage seasonImage;

	[SerializeField]
	private Image backgroundSolid;

	[SerializeField]
	private TMP_Text seasonNameText;

	[SerializeField]
	private TMP_Text priceText;

	[SerializeField]
	private TimerBarUI timerBar;

	[SerializeField]
	private List<BattlePassOfferItem> loot;

	private IFeatureIAP _featureIAP;

	private IFeatureTimer _featureTimer;

	private IFeatureBattlePass _featureBattlePass;

	private IFeaturePossibleLoot _featurePossibleLoot;

	private IEventTime _eventTime;

	public new event Action OnCloseOffer
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public override void Setup(IDataOfferActive progress, DataTypes.SourceType source)
	{
	}

	public override void ResetElement()
	{
	}

	public void OnBuyTap()
	{
	}

	private void UpdateTimer()
	{
	}
}
