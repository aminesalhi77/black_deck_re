using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class ArenaLeagueEndLootPopUp : BaseWindow
{
	[Space]
	[SerializeField]
	private TMP_Text labelText;

	[SerializeField]
	private DownloadImage chestImage;

	[SerializeField]
	private ParticleSystem chestImageFx;

	[SerializeField]
	private Transform claimButtonTransform;

	[Space]
	[SerializeField]
	private LootPanelWithoutScroll lootPanel;

	private IReadOnlyList<IDataModelItem> _items;

	private Action _claimedCallback;

	private IFeatureResources _featureResources;

	private IFeaturePackage _featurePackage;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	public void Setup(LeagueReward reward, ILootPackage lootPackage, Action claimedCallback = null)
	{
	}

	protected override void ResetWindow()
	{
	}

	protected override void OnClose()
	{
	}

	public void OnClaimTap()
	{
	}
}
