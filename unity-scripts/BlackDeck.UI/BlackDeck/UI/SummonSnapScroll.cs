using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

[ExecuteInEditMode]
public class SummonSnapScroll : BaseElement
{
	[SerializeField]
	private ScrollRect scrollRect;

	[SerializeField]
	[Space]
	private float snapSpeed;

	[SerializeField]
	private float stopVelocity;

	[Space]
	[SerializeField]
	private float scaleMin;

	[SerializeField]
	private float scaleMax;

	[SerializeField]
	private float scaleSpeed;

	[SerializeField]
	private float scaleOffset;

	[Space]
	[SerializeField]
	private float offsetY;

	[SerializeField]
	private float spacing;

	[SerializeField]
	[Space]
	private bool autoScrolling;

	[SerializeField]
	private float autoScrollingSpeed;

	[CompilerGenerated]
	private Action<int> m_OnObjectChangedIndex;

	private readonly List<SummonCardBaseUI> _objects;

	private readonly List<IConfigCard> _summonCardsConfigs;

	private static int maxLoopSize;

	private bool _loopAvailable;

	private bool _dragging;

	private bool _scrolling;

	private bool _needOrderUpdate;

	private RectTransform _content;

	private Vector2 _contentVector;

	private int _objectID;

	private int _prevObjectID;

	private int _realObjectID;

	private int _objectCenter;

	private int _objectCount;

	private int _configCount;

	private Vector2[] _objectsScale;

	private int _scrollTarget;

	private float _timer;

	private float _scrollSpeed;

	private int _tapState;

	private string _elementPoolTag;

	public event Action<int> OnObjectChangedIndex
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

	public void Setup<T>(string elementPoolTag, IReadOnlyList<IConfigCard> summonConfig, Vector2 objectSize, bool enableLoop = true) where T : notnull, SummonCardBaseUI
	{
	}

	private float CalcSize(RectTransform rect)
	{
		return 0f;
	}

	private void UpdatePosition()
	{
	}

	private void FindTarget()
	{
	}

	private void UpdateOrder()
	{
	}

	private void Update()
	{
	}

	private void ScrollToID(int id)
	{
	}

	public void GoToCard(string cardId)
	{
	}

	public void GoToObject(int id, bool ignoreScrolling = false)
	{
	}

	private void ObjectChanged(bool fast = false)
	{
	}

	private void SetupObject(SummonCardBaseUI obj, int id)
	{
	}

	private void UpdateObject(CardBaseUI obj)
	{
	}

	private void NextObject(ref int id)
	{
	}

	private void PrevObject(ref int id)
	{
	}
}
