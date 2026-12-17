using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace BlackDeck.UI;

public class AutoUpgradeButton : MonoBehaviour
{
	[SerializeField]
	private EUpgradeOption upgradeOption;

	[SerializeField]
	private DefaultButton button;

	[SerializeField]
	private GameObject activeState;

	[SerializeField]
	private GameObject disableState;

	[SerializeField]
	private GameObject selectState;

	[CompilerGenerated]
	private Action<AutoUpgradeButton> m_OnClick;

	public EUpgradeOption UpgradeOption => EUpgradeOption.manual;

	public bool IsActiveState
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool IsSelectedState
	{
		set
		{
		}
	}

	public event Action<AutoUpgradeButton> OnClick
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

	public void ClickHandler()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}
}
