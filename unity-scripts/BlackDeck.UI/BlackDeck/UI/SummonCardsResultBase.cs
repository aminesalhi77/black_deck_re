using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackDeck.UI;

public abstract class SummonCardsResultBase : BaseElement
{
	private bool _isForceChip;

	[CompilerGenerated]
	private Action m_OnBack;

	public abstract SummonButton SummonButton { get; }

	public abstract SummonButton? AdSummonButton { get; }

	public abstract float ShowDelay { get; }

	public abstract float FadeDuration { get; }

	public bool IsButtonHide { get; protected set; }

	public event Action OnBack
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

	public virtual void Setup(string chipCurrency, IReadOnlyList<ISummonItem> summonItems, SummonButton? otherSummonButton, SummonButton? otherAdSummonButton, bool isForceChip)
	{
	}

	public abstract void Show();

	public abstract void Skip();

	public abstract void Hide(bool isFast = false);

	public void OnBackTap()
	{
	}

	public void OnSummonAdButtonTap()
	{
	}

	public void OnSummonButtonTap()
	{
	}
}
