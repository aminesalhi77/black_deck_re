using System;
using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;

namespace BlackDeck.UI;

public class SummonRotateCard : BaseElement
{
	[SerializeField]
	private CanvasGroup canvasGroup;

	[SerializeField]
	private CanvasGroup emptyState;

	[SerializeField]
	private CanvasGroup normalState;

	[SerializeField]
	private DefaultButton emptyButton;

	[SerializeField]
	private SummonCardUI summonCard;

	[SerializeField]
	private CanvasGroup legendaryBackState;

	[SerializeField]
	private CanvasGroup epicBackState;

	[SerializeField]
	private CanvasGroup rareBackState;

	[SerializeField]
	private GameObject legendaryState;

	[SerializeField]
	private GameObject epicState;

	[SerializeField]
	private GameObject rareState;

	[SerializeField]
	private float fadeDuration;

	[SerializeField]
	private float rotateDuration;

	private ISummonItem _summonItem;

	private IConfigCard? _configCard;

	private Tween _animationFade;

	private Tween _animationRotate;

	private bool _isOpen;

	[CompilerGenerated]
	private Action m_OnOpen;

	[CompilerGenerated]
	private Action<IConfigCard?> m_OnTapEvent;

	public bool IsOpen => false;

	public IConfigCard? ConfigCard => null;

	public event Action OnOpen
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

	public event Action<IConfigCard?> OnTapEvent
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

	public void Setup(ISummonItem summonItem)
	{
	}

	public override void ResetElement()
	{
	}

	public void OnTap()
	{
	}

	public void PlayOpenAnimation()
	{
	}

	public void HideBySummoningGate(bool isFast)
	{
	}

	public void ShowBySummoningGate()
	{
	}
}
