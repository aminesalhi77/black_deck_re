using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class BeStrongerPopup : BaseWindow
{
	[SerializeField]
	private GameObject upgradeArtifactsGo;

	[SerializeField]
	private Transform upgradeArtifactsRoot;

	[SerializeField]
	private DefaultButton summonButton;

	[SerializeField]
	private DefaultButton upgradeButton;

	private IFeatureCardCollection _featureCardCollection;

	private IFeatureSummon _featureSummon;

	private IFeatureRank _featureRank;

	private readonly List<CardUIUpgradeArtifactsItem> _items;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	public void OnDestroy()
	{
	}

	private void SummonClickHandler()
	{
	}

	private void UpgradeClickHandler()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}
}
