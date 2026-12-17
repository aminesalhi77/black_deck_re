using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class CalendarDayPanel : BaseOfferPanel
{
	[SerializeField]
	private Transform rewardsRoot;

	[SerializeField]
	private GameObject claimState;

	[SerializeField]
	private GameObject dayState;

	[SerializeField]
	private TMP_Text dayText;

	private readonly DisabledState _disabledState;

	private readonly List<CalendarOfferItem> _rewards;

	private bool _isClaim;

	private UniTask _buyOffer;

	public bool IsClaim => false;

	public override void Setup(IDataOfferActive progress, DataTypes.SourceType source)
	{
	}

	public override void ResetElement()
	{
	}

	public void SetDay(int dayIndex, bool isClaimState)
	{
	}

	public void OnClaimTap()
	{
	}
}
