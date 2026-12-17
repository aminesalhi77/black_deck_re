using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class InfoBlock : BaseElement
{
	[Header("Upgrade State")]
	[SerializeField]
	private GameObject upgradeState;

	[SerializeField]
	private GameObject visibleArtifactsUpgradeState;

	[SerializeField]
	private CardSkillsPanel upgradeSkillsPanel;

	[SerializeField]
	private GameObject upgradeSkillsState;

	[SerializeField]
	private SwapStateButton upgradeSkillsButton;

	[SerializeField]
	private GameObject notificationUpgradeSkillsState;

	[SerializeField]
	private ItemSlotsPanel upgradeItemSlotsPanel;

	[SerializeField]
	private GameObject lockArtifactsState;

	[SerializeField]
	private TMP_Text lockArtifactsText;

	[Header("Simple State")]
	[SerializeField]
	private GameObject simpleState;

	[SerializeField]
	private GameObject visibleArtifactsSimpleState;

	[SerializeField]
	private CardSkillsPanel simpleSkillsPanel;

	[SerializeField]
	private SetsInfo simpleSetsInfo;

	[SerializeField]
	[Header("Simple With Artifacts State")]
	private GameObject simpleWithArtifactsState;

	[SerializeField]
	private CardSkillsPanel simpleWithArtifactsSkillsPanel;

	[SerializeField]
	private ItemSlotsPanel simpleWithArtifactsItemSlotsPanel;

	private IFeatureCardAbilityUpgrade _featureCardAbilityUpgrade;

	private IFeatureRank _featureRank;

	private IDeckCard _deckCard;

	private CardInfoViewMode _viewMode;

	private IRankLock _lockArtifactsRank;

	public bool IsAutoEquipments => false;

	public void Setup(IDeckCard deckCard, CardInfoViewMode viewMode)
	{
	}

	private void SimpleState()
	{
	}

	private void SimpleWithArtifactsStateState()
	{
	}

	private void UpgradeState()
	{
	}

	public override void ResetElement()
	{
	}

	public void Refresh()
	{
	}

	public void UpdateUpgradeSkillsNotification()
	{
	}

	private void UpdateUpgradeSkillsButton()
	{
	}

	private void OnItemTap(ItemSlot slot)
	{
	}

	public void OnArtifactsLockedButtonClicked()
	{
	}

	public void UpdateAutoEquip()
	{
	}
}
