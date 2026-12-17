using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class ClaimRewardsPopUp : BaseWindow
{
	[SerializeField]
	private Transform rewardsRoot;

	[SerializeField]
	private EffectScroll scroll;

	[SerializeField]
	private TMP_Text titleText;

	[SerializeField]
	private Transform claimButtonTransform;

	private IReadOnlyList<IDataModelItem> _items;

	private readonly List<LootItem> _rewards;

	private Action _claimedCallback;

	private IFeatureResources _featureResources;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	public void Setup(IReadOnlyList<IDataModelItem> items, string title, Action claimedCallback = null)
	{
	}

	protected override void ResetWindow()
	{
	}

	public void OnClaimTap()
	{
	}

	protected override void OnClose()
	{
	}
}
