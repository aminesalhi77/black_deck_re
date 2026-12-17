using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace BlackDeck.UI;

public class BaseSwitcherPopUp<T> : BasePopUp where T : notnull, Enum
{
	[Serializable]
	public class TabButton
	{
		public T type;

		public SwapStateButton button;
	}

	[CompilerGenerated]
	private Action<int> m_OnSelectedEvent;

	[SerializeField]
	private GameObject disableFilterState;

	[Space]
	[SerializeField]
	protected TabButton[] tabButtons;

	public int EnumValue { get; private set; }

	public event Action<int> OnSelectedEvent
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

	public void Show(T enumType, bool isSelect = true)
	{
	}

	public override void Close()
	{
	}

	private void Select(T enumType, bool isSelect)
	{
	}

	public void OnSelected(int enumValue)
	{
	}

	protected override List<GameObject> GetTapGameObjects()
	{
		return null;
	}
}
