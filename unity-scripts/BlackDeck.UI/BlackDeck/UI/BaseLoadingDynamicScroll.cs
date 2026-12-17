using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace BlackDeck.UI;

public abstract class BaseLoadingDynamicScroll<TGrid, TView, TController> : BaseElement where TGrid : notnull, DynamicGrid<TView, TController> where TView : notnull, PoolElement, ILoadingScrollView where TController : notnull, ICustomCellSize, IEquatable<TController>
{
	[CompilerGenerated]
	private Action<bool> m_OnLoadingStart;

	[SerializeField]
	private TGrid dynamicGrid;

	[SerializeField]
	private LoadingScroll loadingScroll;

	private Func<IEnumerable<TController>> _controllersFunc;

	private Func<string> _prevCursorFunc;

	private Func<string> _nextCursorFunc;

	private Func<bool> _autoLoadPrevFunc;

	private Func<bool> _autoLoadNextFunc;

	private List<TController> _controllers;

	public TGrid DynamicGrid => null;

	public LoadingScroll LoadingScroll => null;

	public event Action<bool> OnLoadingStart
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

	public void Setup(Func<IEnumerable<TController>> controllersFunc, Func<string> prevCursorFunc, Func<string> nextCursorFunc, Func<bool> autoLoadPrevFunc = null, Func<bool> autoLoadNextFunc = null)
	{
	}

	public override void ResetElement()
	{
	}

	public void UpdateGrid()
	{
	}

	private void OnLoadingPrev()
	{
	}

	private void OnLoadingNext()
	{
	}

	protected abstract TController CreateLoadingElement(bool isNext);

	private float CalculateShift(TController firstElement, bool isLoadingPrev, TController loadingPrev)
	{
		return 0f;
	}
}
