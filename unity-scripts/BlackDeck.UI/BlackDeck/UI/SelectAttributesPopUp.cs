using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class SelectAttributesPopUp : BaseWindowWithData<OfferPopUpWindowData>, ISubWindow
{
	[CompilerGenerated]
	private Action<int, int> m_OkTapEvent;

	[SerializeField]
	private TMP_Text titleText;

	[SerializeField]
	private TabsPanel tabsAttackTypePanel;

	[SerializeField]
	private TabsPanel tabsFactionPanel;

	[SerializeField]
	private OfferDeckPanel offerDeckPanel;

	[SerializeField]
	private AttackTypeIcon meleeAttackTypeIcon;

	[SerializeField]
	private AttackTypeIcon rangeAttackTypeIcon;

	private string _titleTextFormat;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public event Action<int, int> OkTapEvent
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

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	public void OnOkTap()
	{
	}
}
