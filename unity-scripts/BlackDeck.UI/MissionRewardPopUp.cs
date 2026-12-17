using System.Collections.Generic;
using BlackDeck;
using BlackDeck.UI;
using TMPro;
using UnityEngine;

public class MissionRewardPopUp : BaseWindowWithData<MissionRewardPopUpData>, ISubWindow
{
	[SerializeField]
	private EffectScroll scroll;

	[SerializeField]
	private TextMeshProUGUI label;

	[SerializeField]
	private GameObject okButton;

	[SerializeField]
	private Transform lootParent;

	private IFeatureResources featureResources;

	private readonly List<LootItem> lootItems;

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

	public void OnButtonClick()
	{
	}
}
