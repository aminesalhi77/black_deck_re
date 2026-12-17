using System;
using BlackDeck.UI;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class NestedScroll : EffectScroll
{
	public ScrollRect ParentScroll;

	private bool routeToParent;

	private void DoForParents<T>(Action<T> action) where T : notnull, IEventSystemHandler
	{
	}

	public override void OnInitializePotentialDrag(PointerEventData eventData)
	{
	}

	public override void OnDrag(PointerEventData eventData)
	{
	}

	public override void OnBeginDrag(PointerEventData eventData)
	{
	}

	public override void OnEndDrag(PointerEventData eventData)
	{
	}
}
