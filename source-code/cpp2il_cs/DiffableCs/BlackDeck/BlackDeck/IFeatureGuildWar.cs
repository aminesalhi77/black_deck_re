namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureGuildWar : IFeature
{

	public event Action OnDailyRewardsChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public NetworkGuildWarAction CurrentBattleWarAction
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public NetworkGuildWarChampion DefenderChampion
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public List<IDataModelCard> TestFightCards
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnDailyRewardsChanged(Action value) { }

	[NullableContext(0)]
	public ValueTuple<Int32, Int32> CalculateAltarHealth(NetworkUserInfo userInfo) { }

	[NullableContext(0)]
	public ValueTuple<Int32, Int32> CalculateDeckPower(NetworkUserInfo userInfo, bool isGodSlot) { }

	[NullableContext(0)]
	public ValueTuple<BigNumber, Int32> CalculateUserDecksPower(NetworkUserInfo userInfo) { }

	public bool CheckAlreadyAttacked() { }

	public UniTask CheckDailyReward(CancellationToken token) { }

	public bool CheckEnergy() { }

	[NullableContext(0)]
	public UniTask<Boolean> CheckWeeklyReward(bool isAddRewards) { }

	public UniTask ClaimWeeklyReward(NetworkGuildWarMetadataLeaderboard leaderboard, IReadOnlyList<IDataModelItem> loot) { }

	[NullableContext(0)]
	public ValueTuple<GuildWarPosition, Int32> ConvertPosition(int position) { }

	public int ConvertPosition(GuildWarPosition warPosition, int deckIndex) { }

	public UniTask FillDecks(IReadOnlyList<IGuildWarBastionInfo> bastionInfos, CancellationToken token) { }

	public UniTask FillDecks(IEnumerable<NetworkGuildWarChampion> champions, bool attackDeck, CancellationToken token) { }

	public NetworkGuildWarAction get_CurrentBattleWarAction() { }

	public NetworkGuildWarChampion get_DefenderChampion() { }

	public List<IDataModelCard> get_TestFightCards() { }

	public IEnumerable<NetworkGuildWarChampion> GetActiveChampions(string warId, string guildId) { }

	public IEnumerable<NetworkGuildWarChampion> GetAllChampions(string warId, string guildId) { }

	public int GetAllPointsFromSlot(string warId) { }

	public IReadOnlyList<IGuildWarBastionInfo> GetBastionInfos(string warId, IConfigGuildWarMapLocation locationConfig, bool isDefense, IReadOnlyList<IGuildWarBastionInfo> lastData) { }

	public IReadOnlyList<IGuildWarBastionInfo> GetBastionInfosNextWar(IConfigGuildWarMapLocation locationConfig, IReadOnlyList<IGuildWarBastionInfo> lastData) { }

	public int GetCapturePointsFromBastion(string warId, GuildWarPosition position) { }

	public string GetCastlePositionName(GuildWarPosition bastion) { }

	public NetworkGuildWarChampion GetChampion(string warId, string userId) { }

	public DateTime GetCurrentMonday(DateTime currentDate) { }

	[NullableContext(2)]
	public NetworkGuildWarChampion GetCurrentSelfChampion() { }

	[NullableContext(2)]
	public NetworkGuildWarInfo GetCurrentWar(bool isCheckEmptyWar = true) { }

	public IReadOnlyList<GuildWarDay> GetCurrentWeek() { }

	public NetworkGuildInfo GetEnemyGuildInfo(string guildId) { }

	public NetworkGuildInfo GetEnemyGuildInfoAtUserId(string userId) { }

	public int GetFilledDecksCount() { }

	public UniTask<IReadOnlyList`1<NetworkGuildWarLeaderboard>> GetGuildLeaderboard(int week, CancellationToken token) { }

	public IEnumerable<NetworkGuildWarAction> GetGuildWarActions(string warId) { }

	public int GetGuildWarBastionScore(string warId, GuildWarPosition bastion, bool isOffense) { }

	public string GetGuildWarDayOfWeekString(string dayOfWeek) { }

	public NetworkGuildWarInfo GetGuildWarInfo(string warId) { }

	public string GetGuildWarLogPopUpTitle(NetworkGuildWarInfo warInfo) { }

	[NullableContext(0)]
	public ValueTuple<Int32, Int32> GetGuildWarScore(string warId) { }

	public int GetGuildWarsRewardsAlert() { }

	public string GetGuildWarStartDateString(NetworkGuildWarInfo warInfo) { }

	public Dictionary<String, ValueTuple`2<NetworkGuildWarChampion, Int32>> GetGuildWarTopAttackers(string warId) { }

	public Dictionary<String, ValueTuple`2<NetworkGuildWarChampion, Int32>> GetGuildWarTopDefenders(string warId) { }

	public string GetLeagueName(GuildWarLeague league) { }

	public DateTime GetNextWarStartTime() { }

	public string GetNextWarStartTimeString() { }

	public IEnumerable<NetworkGuildWarChampion> GetPlanedActiveChampions() { }

	public IEnumerable<NetworkGuildWarChampion> GetPlanedAllChampions() { }

	[NullableContext(2)]
	public NetworkGuildWarChampion GetPlanedSelfChampion() { }

	public IReadOnlyList<GuildWarDay> GetPreviousWeek() { }

	public string GetPreviousWeekDateString() { }

	public NetworkGuildWarChampion GetSelfChampion(string warId) { }

	public DateTime GetTime() { }

	[NullableContext(2)]
	public NetworkGuildWarInfo GetWar(DateTime timeUtc) { }

	public string GetWarEndTimeString(string warId) { }

	public UniTask<NetworkGuildWarAction> GuildWarBattleBegan(string userIdAttacker, string userIdDefender, string userDeckIdAttacker, string userDeckIdDefender, int userDpAttacker, int userDpDefender, int position, int battleStartDpDefender, CancellationToken token) { }

	public UniTask<NetworkRequestBase2`1<NetworkResultGuildWarBattleResult>> GuildWarBattleComplete(NetworkGuildWarAction guildWarAction, string defenderDeckId, List<String> defenderKilledCards, int cardsCount, int pointsAll, CancellationToken token) { }

	public UniTask<IReadOnlyList`1<NetworkGuildWarAction>> GuildWarBattleEmpty(string wardId, CancellationToken token) { }

	public UniTask<NetworkGuildWarAction> GuildWarGodBattleBegan(string userIdAttacker, string userIdDefender, string userDeckIdAttacker, string userDeckIdDefender, int userDpAttacker, int userDpDefender, int position, int battleStartDpDefender, int userAltarHpDefender, int battleStartAltarHpDefender, CancellationToken token) { }

	public UniTask<NetworkRequestBase2`1<NetworkResultGuildWarGodBattleResult>> GuildWarGodBattleComplete(NetworkGuildWarAction guildWarAction, string defenderDeckId, int pointsAll, int altarDamageReceived, CancellationToken token) { }

	public bool IsAlreadyAttacked(IDeckCard deckCard) { }

	public bool IsAlreadyAttacked(int deckIndex, DeckType deckType) { }

	public bool IsAvailableGuildWars() { }

	public bool IsCaptureBastionBattleEmpty(string warId, int position) { }

	public bool IsCurrentWar(string warId) { }

	public bool IsCurrentWarChampion(string userId) { }

	public bool IsDailyReward(string warId) { }

	public bool IsDefenderDead(NetworkGuildWarAction action) { }

	public bool IsInFightAction(NetworkGuildWarAction action) { }

	public bool IsInWar() { }

	public bool IsLockMapLocation(GuildWarPosition warPosition, IEnumerable<NetworkGuildWarAction> actions) { }

	public void OpenChampionsPopUp(string warId, string guildId, bool isPlanningState) { }

	public void OpenGuildWarInfoPopUp(GuildWarLeague league = 0, bool showRules = false) { }

	public void OpenGuildWarLogPopUp(string warId) { }

	public void OpenGuildWarTopWarriorsPopUp(string warId) { }

	[CompilerGenerated]
	public void remove_OnDailyRewardsChanged(Action value) { }

	[NullableContext(0)]
	public UniTask<Boolean> SelectDeck(GuildWarPosition warPosition, int deckIndex, int slot, CancellationToken token) { }

	public void set_CurrentBattleWarAction(NetworkGuildWarAction value) { }

	public void set_DefenderChampion(NetworkGuildWarChampion value) { }

	public void set_TestFightCards(List<IDataModelCard> value) { }

	public void SetDisableNewWarAlert() { }

	public UniTask UpdateChampions(List<String> userIds, bool autoChampions, CancellationToken token) { }

}

