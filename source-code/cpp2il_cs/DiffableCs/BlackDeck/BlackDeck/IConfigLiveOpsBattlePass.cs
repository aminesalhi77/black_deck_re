namespace BlackDeck;

[NullableContext(1)]
public interface IConfigLiveOpsBattlePass
{

	public long AdsCooldown
	{
		 get { } //Length: 0
	}

	public int AdsViewExp
	{
		 get { } //Length: 0
	}

	public Color BackgroundColor
	{
		 get { } //Length: 0
	}

	public int BonusLevelRepeat
	{
		 get { } //Length: 0
	}

	public string DefaultOfferId
	{
		 get { } //Length: 0
	}

	public int FirstBonusLevel
	{
		 get { } //Length: 0
	}

	public bool IsAnyPassTournament
	{
		 get { } //Length: 0
	}

	public bool IsDefaultTournament
	{
		 get { } //Length: 0
	}

	public bool IsPremiumTournament
	{
		 get { } //Length: 0
	}

	public int LevelExp
	{
		 get { } //Length: 0
	}

	public int LevelsUnlockPrice10
	{
		 get { } //Length: 0
	}

	public int LevelsUnlockPrice5
	{
		 get { } //Length: 0
	}

	public int LevelUnlockPrice
	{
		 get { } //Length: 0
	}

	public string PremiumOfferId
	{
		 get { } //Length: 0
	}

	public string TournamentId
	{
		 get { } //Length: 0
	}

	public int TournamentUnlockLevel
	{
		 get { } //Length: 0
	}

	public long get_AdsCooldown() { }

	public int get_AdsViewExp() { }

	public Color get_BackgroundColor() { }

	public int get_BonusLevelRepeat() { }

	public string get_DefaultOfferId() { }

	public int get_FirstBonusLevel() { }

	public bool get_IsAnyPassTournament() { }

	public bool get_IsDefaultTournament() { }

	public bool get_IsPremiumTournament() { }

	public int get_LevelExp() { }

	public int get_LevelsUnlockPrice10() { }

	public int get_LevelsUnlockPrice5() { }

	public int get_LevelUnlockPrice() { }

	public string get_PremiumOfferId() { }

	public string get_TournamentId() { }

	public int get_TournamentUnlockLevel() { }

	public string GetTournamentRulesKey() { }

}

