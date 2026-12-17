using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace BlackDeck.UI;

public class SetTitle : PoolElement
{
	[CompilerGenerated]
	private static Action<SetTitle> m_OnOpenChanged;

	[SerializeField]
	private SetPanel setPanel;

	[SerializeField]
	private GameObject badState;

	[SerializeField]
	private CanvasGroup topArrowState;

	[SerializeField]
	private CanvasGroup bottomArrowState;

	private IConfigSetEquipment _configSetEquipment;

	private SetContent _setContent;

	private bool _isOpenInit;

	private bool _isOpen;

	public bool IsOpen => false;

	public IConfigSetEquipment ConfigSetEquipment => null;

	public string SetId => null;

	public static event Action<SetTitle> OnOpenChanged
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

	public void Setup(IConfigSetEquipment configSetEquipment, SetContent setContent)
	{
	}

	public override void ResetElement()
	{
	}

	public void SetBadState(bool isBadState)
	{
	}

	public void OnSetIsOpen(bool isOpen)
	{
	}
}
