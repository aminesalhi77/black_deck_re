using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildBossChestClaimedPopUp : BaseWindowWithData<GuildBossChestClaimedWindowData>, IGuildWindow
{
	[SerializeField]
	private GuildBossProgressPanel progressPanel;

	[SerializeField]
	private TMP_Text label;

	[SerializeField]
	private DownloadImage image;

	[SerializeField]
	private DownloadImage additionalIcon;

	[SerializeField]
	private ParticleSystem particleSystem;

	[SerializeField]
	private LootPanelWithoutScroll lootPanel;

	[SerializeField]
	private EffectScroll scroll;

	[SerializeField]
	private GameObject additionalIconState;

	[SerializeField]
	private GameObject iconDoubleState;

	[SerializeField]
	private GameObject doubleState;

	private IFeaturePackage _featurePackage;

	private IFeatureRewards _featureRewards;

	private IReadOnlyList<IDataModelItem> _loot;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	private void GenerateLoot()
	{
	}
}
