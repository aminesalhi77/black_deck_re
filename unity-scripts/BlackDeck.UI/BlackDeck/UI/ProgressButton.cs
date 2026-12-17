using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class ProgressButton : PoolElement
{
	[CompilerGenerated]
	private static Action<ProgressButton> m_OnTapEvent;

	[SerializeField]
	private TMP_Text numberText;

	[SerializeField]
	private GameObject disableState;

	[SerializeField]
	private GameObject normalState;

	[SerializeField]
	private GameObject activeState;

	[SerializeField]
	private DefaultButton button;

	private int _index;

	private bool _isDisable;

	public int Index => 0;

	public static event Action<ProgressButton> OnTapEvent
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

	public void Setup(IDataOfferActive progress, int index)
	{
	}

	public void SetActive(bool isActive)
	{
	}

	public void OnTap()
	{
	}
}
