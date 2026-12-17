namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConfigGods", menuName = "ScriptableObject/Gods/ConfigGods", order = 103)]
[Nullable(0)]
[NullableContext(1)]
public class ConfigGods : BaseConfig, IConfigGods
{
	[SerializeField]
	internal List<ConfigEnemyGods> enemyGods; //Field offset: 0x18
	[SerializeField]
	internal List<FragmentSummonCardConfig> fragments; //Field offset: 0x20
	[SerializeField]
	internal BaseConfig outAbility; //Field offset: 0x28
	[SerializeField]
	internal bool isTestFight; //Field offset: 0x30
	[SerializeField]
	internal bool isPreviewInfoButton; //Field offset: 0x31

	public override IReadOnlyList<IConfigEnemyGods> EnemyGods
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IFragmentSummonCardConfig> Fragments
	{
		 get { } //Length: 8
	}

	public override bool IsPreviewInfoButton
	{
		 get { } //Length: 8
	}

	public override bool IsTestFight
	{
		 get { } //Length: 8
	}

	public override IConfigAbilityBase OutAbility
	{
		 get { } //Length: 108
	}

	public ConfigGods() { }

	public override IReadOnlyList<IConfigEnemyGods> get_EnemyGods() { }

	public override IReadOnlyList<IFragmentSummonCardConfig> get_Fragments() { }

	public override bool get_IsPreviewInfoButton() { }

	public override bool get_IsTestFight() { }

	public override IConfigAbilityBase get_OutAbility() { }

}

