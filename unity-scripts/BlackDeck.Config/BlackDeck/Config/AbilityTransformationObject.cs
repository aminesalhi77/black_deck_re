using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "TransformationAbility", menuName = "ScriptableObject/PassiveAbilities/TransformationAbility", order = 60)]
internal class AbilityTransformationObject : AbilityBaseObject, IConfigAbilityTransformation
{
	[SerializeField]
	[Header("Inherit")]
	private ConfigEnums.AbilitySkillsInheritSource skillsInheritSource;

	[SerializeField]
	private bool inheritEffects;

	[SerializeField]
	private bool inheritDamage;

	[SerializeField]
	[Header("Unique")]
	private ConfigEnums.TransformMode transformInto;

	[SerializeField]
	private CardConfig transformationCard;

	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;

	public ConfigEnums.TransformMode TransformInto => ConfigEnums.TransformMode.Self;

	public IConfigCard TransformationCard => null;

	public ConfigEnums.AbilitySkillsInheritSource SkillsInheritSource => ConfigEnums.AbilitySkillsInheritSource.None;

	public bool InheritEffects => false;

	public bool InheritDamage => false;
}
