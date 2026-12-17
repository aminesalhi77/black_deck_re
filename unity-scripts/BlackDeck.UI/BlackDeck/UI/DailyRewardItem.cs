using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class DailyRewardItem : GameItem
{
	[SerializeField]
	private GameObject selectedState;

	[SerializeField]
	private GameObject checkState;

	[SerializeField]
	private GameObject dayState;

	[SerializeField]
	private GameObject collectState;

	[SerializeField]
	private TMP_Text titleText;

	[SerializeField]
	private GameObject disableState;

	[SerializeField]
	private GameObject lightState;

	[SerializeField]
	private GameObject lightParticlesState;

	[SerializeField]
	private GameObject rarityFrameState;

	[SerializeField]
	private Image rarityFrameImage;

	[Space]
	[SerializeField]
	private AdBubbleTimerReduce adBubble;

	private IFeatureAdRewards _featureAdRewards;

	private IDataModelItem _inItem;

	private bool _isSelectedState;

	private Action<IDataModelItem> _onShowReward;

	public void Setup(IDataModelItem inItem, Action<IDataModelItem> onShowReward)
	{
	}

	public void ShowAdBubble(bool enable, string text, bool isAdTicket, UnityAction onClick)
	{
	}

	public override void ResetElement()
	{
	}

	public void SetTitleText(string text)
	{
	}

	public void SetSelectedState(bool isSelectedState)
	{
	}

	public void SetDisableState(bool isDisableState)
	{
	}

	public void SetLightState(bool isLightState)
	{
	}

	public void SetRarityFrameState(bool isRarityFrame)
	{
	}

	public void SetRarityFrameColor(Color colorFrame)
	{
	}

	public void OnTap()
	{
	}
}
