using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class CardSkillsPanel : BaseElement
{
	[SerializeField]
	private GameObject normalState;

	[SerializeField]
	private GameObject noSkillsState;

	[SerializeField]
	private Transform line1;

	[SerializeField]
	private Transform line2;

	[SerializeField]
	private bool isMayBeEmpty;

	[SerializeField]
	private bool isSmall;

	private IFeatureCardAbilityUpgrade _featureCardAbilityUpgrade;

	private IFeatureFoil _featureFoil;

	private IFeatureCardTraits _featureCardTraits;

	private bool _isSkills;

	private readonly List<SkillSlot> _slots;

	private bool _isLine2NotNull;

	private readonly int _skillsInLineGods;

	public bool IsSkills => false;

	public override void OnCreate()
	{
	}

	public void Setup(IDeckCard deckCard, bool isOnlyUpgraded = false)
	{
	}

	public override void ResetElement()
	{
	}

	private void SortSlots()
	{
	}
}
