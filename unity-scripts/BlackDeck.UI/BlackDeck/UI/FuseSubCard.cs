using System;
using System.Runtime.CompilerServices;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

[PoolIgnore]
public class FuseSubCard : CardBaseUI, IFuseSubCard
{
	[CompilerGenerated]
	private static Action<FuseSubCard> m_OnSelectSubFuse;

	[Space]
	[SerializeField]
	private PanelCardRarity panelCardRarity;

	[Space]
	[SerializeField]
	private StarsPanel stars;

	[SerializeField]
	private TextMeshProUGUI levelText;

	[SerializeField]
	[Space]
	private GameObject alert;

	[SerializeField]
	private GameObject loop;

	[Space]
	[SerializeField]
	private SwapStateButton swapStateButton;

	[Space]
	[SerializeField]
	private Material grayMaterial;

	[Space]
	[SerializeField]
	private CanvasGroup cardLightGold;

	private IFeatureFuse _featureFuse;

	private FuseCardStatus _status;

	private Sequence _effectTween;

	private bool _isLight;

	private Tween _lightTween;

	public IConfigFuseCard MainFuseConfig { get; private set; }

	public IConfigFuseCard MyFuseConfig { get; private set; }

	public IDeckCard Card { get; private set; }

	public int SlotIndex { get; private set; }

	public static event Action<FuseSubCard> OnSelectSubFuse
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

	protected override bool RarityFrameVisible()
	{
		return false;
	}

	public override void OnCreate()
	{
	}

	public void Setup(IConfigFuseCard mainFuseConfig, IConfigFuseCard myFuseConfig, IDeckCard card, FuseCardStatus status, bool isHaseFuse, int slotIndex)
	{
	}

	public void SelectFuse()
	{
	}

	public void CardClick()
	{
	}

	private void ChangeStatus(FuseCardStatus status)
	{
	}

	private void ChangeCardData(IDeckCard card)
	{
	}

	public void Select(bool isSelect)
	{
	}

	private void UpdateStatus()
	{
	}

	private void SetStateLight(bool state)
	{
	}
}
