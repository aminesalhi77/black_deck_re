namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
internal class ConfigLiveOpsBattlePass : BaseConfig, IConfigLiveOpsBattlePass, ISerializationCallbackReceiver
{
	[Nullable(2)]
	[SerializeField]
	private LiveOpsBattlePassCommonData commonData; //Field offset: 0x18
	[Nullable(2)]
	[SerializeField]
	private LiveOpsBattlePassTournamentData tournamentData; //Field offset: 0x20
	private ObscuredInt _obscuredLevelUnlockPrice; //Field offset: 0x28
	private ObscuredInt _obscuredLevelsUnlockPrice5; //Field offset: 0x3C
	private ObscuredInt _obscuredLevelsUnlockPrice10; //Field offset: 0x50

	public override long AdsCooldown
	{
		 get { } //Length: 28
	}

	public override int AdsViewExp
	{
		 get { } //Length: 28
	}

	public override Color BackgroundColor
	{
		 get { } //Length: 32
	}

	public override int BonusLevelRepeat
	{
		 get { } //Length: 28
	}

	public override string DefaultOfferId
	{
		 get { } //Length: 28
	}

	public override int FirstBonusLevel
	{
		 get { } //Length: 28
	}

	public override bool IsAnyPassTournament
	{
		 get { } //Length: 28
	}

	public override bool IsDefaultTournament
	{
		 get { } //Length: 28
	}

	public override bool IsPremiumTournament
	{
		 get { } //Length: 28
	}

	public override int LevelExp
	{
		 get { } //Length: 28
	}

	public override int LevelsUnlockPrice10
	{
		 get { } //Length: 48
	}

	public override int LevelsUnlockPrice5
	{
		 get { } //Length: 48
	}

	public override int LevelUnlockPrice
	{
		 get { } //Length: 48
	}

	public override string PremiumOfferId
	{
		 get { } //Length: 28
	}

	public override string TournamentId
	{
		 get { } //Length: 92
	}

	public override int TournamentUnlockLevel
	{
		 get { } //Length: 28
	}

	public ConfigLiveOpsBattlePass() { }

	public override long get_AdsCooldown() { }

	public override int get_AdsViewExp() { }

	public override Color get_BackgroundColor() { }

	public override int get_BonusLevelRepeat() { }

	public override string get_DefaultOfferId() { }

	public override int get_FirstBonusLevel() { }

	public override bool get_IsAnyPassTournament() { }

	public override bool get_IsDefaultTournament() { }

	public override bool get_IsPremiumTournament() { }

	public override int get_LevelExp() { }

	public override int get_LevelsUnlockPrice10() { }

	public override int get_LevelsUnlockPrice5() { }

	public override int get_LevelUnlockPrice() { }

	public override string get_PremiumOfferId() { }

	public override string get_TournamentId() { }

	public override int get_TournamentUnlockLevel() { }

	public override string GetTournamentRulesKey() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	public void UpdateData(LiveOpsBattlePassCommonData common, LiveOpsBattlePassTournamentData tournament) { }

	public void UpdateData(LiveOpsBattlePassCommonData commonData, LiveOpsBattlePassTournamentData tournamentData, string eventId) { }

	private void ValidateFields(string eventId) { }

}

