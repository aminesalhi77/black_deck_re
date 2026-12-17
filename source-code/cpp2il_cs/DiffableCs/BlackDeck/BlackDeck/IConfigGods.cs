namespace BlackDeck;

[NullableContext(1)]
public interface IConfigGods
{

	public IReadOnlyList<IConfigEnemyGods> EnemyGods
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IFragmentSummonCardConfig> Fragments
	{
		 get { } //Length: 0
	}

	public bool IsPreviewInfoButton
	{
		 get { } //Length: 0
	}

	public bool IsTestFight
	{
		 get { } //Length: 0
	}

	public IConfigAbilityBase OutAbility
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigEnemyGods> get_EnemyGods() { }

	public IReadOnlyList<IFragmentSummonCardConfig> get_Fragments() { }

	public bool get_IsPreviewInfoButton() { }

	public bool get_IsTestFight() { }

	public IConfigAbilityBase get_OutAbility() { }

}

