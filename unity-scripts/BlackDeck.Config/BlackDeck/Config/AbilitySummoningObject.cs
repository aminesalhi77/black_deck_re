using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "SummoningAbility", menuName = "ScriptableObject/PassiveAbilities/SummoningAbility", order = 60)]
internal class AbilitySummoningObject : AbilityBaseObject, IConfigAbilitySummoning
{
	[Header("Inherit")]
	[SerializeField]
	private ConfigEnums.AbilitySkillsInheritSource skillsInheritSource;

	[Header("Unique")]
	[SerializeField]
	private ConfigEnums.AbilitySummonSource summonSource;

	[SerializeField]
	private CardConfig summonCard;

	[SerializeField]
	private int summonCount;

	[SerializeField]
	private bool opponentSide;

	[SerializeField]
	private bool allowDeck;

	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;

	public ConfigEnums.AbilitySummonSource SummonSource => ConfigEnums.AbilitySummonSource.Card;

	public IConfigCard SummonCard => null;

	public int SummonCount => 0;

	public bool OpponentSide => false;

	public bool AllowDeck => false;

	public ConfigEnums.AbilitySkillsInheritSource SkillsInheritSource => ConfigEnums.AbilitySkillsInheritSource.None;
}
