using System;
using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackDeck.UI;

public class PageHorizontalEffectScroll : EffectScroll
{
	[SerializeField]
	private float transitionTime;

	[CompilerGenerated]
	private Action<int>? m_OnPageChanged;

	[CompilerGenerated]
	private Action? m_OnScrollChangeStart;

	[CompilerGenerated]
	private Action? m_OnScrollChangeEnd;

	private int _pageCount;

	private int _currentPage;

	private float _pageNormalizedSize;

	private bool _isDragging;

	private Tween _tween;

	public int PageCount
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int CurrentPage
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public event Action<int>? OnPageChanged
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

	public event Action? OnScrollChangeStart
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

	public event Action? OnScrollChangeEnd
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

	private void SetPageCount(int value)
	{
	}

	private void SetCurrentPage(int value)
	{
	}

	public override void OnBeginDrag(PointerEventData eventData)
	{
	}

	public override void OnEndDrag(PointerEventData eventData)
	{
	}

	private void ThrowToPage(int page)
	{
	}

	private float GetHorizontalNormalizedPositionForPage(int page)
	{
		return 0f;
	}

	private float GetHorizontalNormalizedPosition()
	{
		return 0f;
	}

	private void SetHorizontalNormalizedPosition(float value)
	{
	}

	private void OnTweenCompleteHandler()
	{
	}
}
