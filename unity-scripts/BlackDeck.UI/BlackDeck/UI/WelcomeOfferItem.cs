using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class WelcomeOfferItem : BaseOfferPanel
{
	[CompilerGenerated]
	private static Action<WelcomeOfferItem> m_OnOfferClaim;

	[SerializeField]
	private OfferItem item;

	[SerializeField]
	private GameObject titleNormalState;

	[SerializeField]
	private GameObject titleSelectedState;

	[SerializeField]
	private TMP_Text titleNormalText;

	[SerializeField]
	private TMP_Text titleSelectedText;

	[SerializeField]
	private GameObject selectedState;

	[SerializeField]
	private GameObject checkState;

	[SerializeField]
	private GameObject activeFrameState;

	[SerializeField]
	private GameObject disableState;

	private bool _isSelectedState;

	public bool IsClaim => false;

	public static event Action<WelcomeOfferItem> OnOfferClaim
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

	public void SetDay(int day, bool isSelectedState, bool isCheckState, bool isActiveFrameState)
	{
	}

	public override void ResetElement()
	{
	}

	public void OnClaimTap()
	{
	}

	public void SetSelectedState(bool isSelectedState)
	{
	}

	public void SetCheckState(bool isCheckState)
	{
	}

	public void SetActiveFrameState(bool isActiveFrameState)
	{
	}
}
