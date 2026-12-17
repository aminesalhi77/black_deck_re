using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GodCard : CardUI
{
	[CompilerGenerated]
	private Action<CardDisabledState> m_OnDisabledState;

	[SerializeField]
	private Transform cardTransform;

	[SerializeField]
	private GameObject godsStarsState;

	[SerializeField]
	private GameObject imageState;

	[SerializeField]
	private GameObject shadowState;

	[SerializeField]
	private GameObject altarState;

	[SerializeField]
	private GameObject levelState;

	[SerializeField]
	private GameObject healthState;

	[SerializeField]
	private GameObject godEmptyState;

	[SerializeField]
	private GameObject altarEmptyState;

	[SerializeField]
	private GameObject godEmptyDisableState;

	[SerializeField]
	private GameObject altarEmptyDisableState;

	[SerializeField]
	private GodStars stars;

	[SerializeField]
	private TMP_Text godsLevelText;

	[SerializeField]
	private TMP_Text notCollectedText;

	[SerializeField]
	private AltarCardState altarCardState;

	[SerializeField]
	private GodCardState godCardState;

	[SerializeField]
	[Space]
	private GameObject levelUpNotification;

	[SerializeField]
	private GameObject promoteNotification;

	private IFeatureGods _featureGods;

	private bool _isGodsCardInfoState;

	private bool _isAltarSlot;

	private readonly DisabledState _disabledState;

	public event Action<CardDisabledState> OnDisabledState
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

	public override void OnCreate()
	{
	}

	public override void Setup(ICardBase cardBaseData = null, bool isCollection = false, bool isUnitTypeState = false)
	{
	}

	public override void ResetElement()
	{
	}

	protected override void SetCardSprite(string id)
	{
	}

	public void SetAltarSlot()
	{
	}

	public void SetGodsCardInfoState()
	{
	}

	public void SetGodsBigCardInfoState()
	{
	}

	public void SetGodsBattleResult()
	{
	}

	public void SetGodsSimple()
	{
	}

	protected override void UpdateDataDeckCard()
	{
	}

	public override void SetDisabledState(CardDisabledState state)
	{
	}

	protected override void DisabledStateSetActive(bool isActive)
	{
	}

	private void SetupNotifications(bool isDisabled = false)
	{
	}
}
