using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class BlockTabButton : PoolElement
{
	[CompilerGenerated]
	private static Action<int> m_OnTabSelected;

	[SerializeField]
	private DownloadImage iconImage;

	[SerializeField]
	private PanelCardRarity panelCardRarity;

	[SerializeField]
	private TMP_Text daysText;

	[SerializeField]
	private TMP_Text nameText;

	[SerializeField]
	private StarsPanel starsPanel;

	[SerializeField]
	private GameObject checkState;

	[SerializeField]
	private GameObject activeState;

	[SerializeField]
	private SwapStateButton button;

	private IFeatureRewards _featureRewards;

	private int _index;

	private bool _isDisableState;

	public int Index => 0;

	public static event Action<int> OnTabSelected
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

	public void Setup(int index, IDataModelItem item)
	{
	}

	public override void ResetElement()
	{
	}

	public void SetSelectedState(bool isSelectedState)
	{
	}

	public void SetDisableState(bool isDisableState)
	{
	}

	public void OnTap()
	{
	}
}
