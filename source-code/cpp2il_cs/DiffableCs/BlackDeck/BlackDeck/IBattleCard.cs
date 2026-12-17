namespace BlackDeck;

[NullableContext(1)]
public interface IBattleCard
{

	public int BattleCardID
	{
		 get { } //Length: 0
	}

	public string BattleCardIDStr
	{
		 get { } //Length: 0
	}

	public IBattleLogics BattleLogics
	{
		 get { } //Length: 0
	}

	public IConfigCard Config
	{
		 get { } //Length: 0
	}

	public IDeckCard DeckCard
	{
		 get { } //Length: 0
	}

	public int SlotID
	{
		 get { } //Length: 0
	}

	public IBattleCardState State
	{
		 get { } //Length: 0
	}

	public void CardTransformation(IBattleCardEffect effect, IConfigAbilityTransformation transformationConfig) { }

	public int get_BattleCardID() { }

	public string get_BattleCardIDStr() { }

	public IBattleLogics get_BattleLogics() { }

	public IConfigCard get_Config() { }

	public IDeckCard get_DeckCard() { }

	public int get_SlotID() { }

	public IBattleCardState get_State() { }

	public string GetEffectName() { }

	public bool IsMatchesTag(string targetTag) { }

	public bool IsMatchesTags(IReadOnlyList<IAbilitiesTargetTags> targetTags) { }

	public bool IsMatchesTags(List<String> where, IReadOnlyList<IAbilitiesTargetTags> targetTags) { }

}

