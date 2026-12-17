using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;

namespace BlackDeck.UI;

public class BasePopUp : BaseElement
{
	[CompilerGenerated]
	private Action m_OnClose;

	[SerializeField]
	private GameObject backgroundObject;

	private GameObject _gameObject;

	private Tween _anim;

	private bool _isVisible;

	protected List<GameObject> _tapObjectsCache;

	public bool IsVisible => false;

	public event Action OnClose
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

	public virtual void Show()
	{
	}

	public virtual void Close()
	{
	}

	public override void ResetElement()
	{
	}

	protected virtual List<GameObject> GetTapGameObjects()
	{
		return null;
	}

	private void Update()
	{
	}
}
