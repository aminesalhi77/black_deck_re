using System;
using System.Collections.Generic;
using System.Threading;
using BlackDeck.Network;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureGuildWar : IFeature
{
	NetworkGuildWarAction CurrentBattleWarAction { get; set; }

	NetworkGuildWarChampion DefenderChampion { get; set; }

	List<IDataModelCard> TestFightCards { get; set; }

	event Action OnDailyRewardsChanged;

	string GetLeagueName(ConfigEnums.GuildWarLeague league);

	string GetCastlePositionName(ConfigEnums.GuildWarPosition bastion);

	bool IsAvailableGuildWars();

	int GetAllPointsFromSlot(string warId);

	int GetCapturePointsFromBastion(string warId, ConfigEnums.GuildWarPosition position);

	UniTask<NetworkGuildWarAction> GuildWarBattleBegan(string userIdAttacker, string userIdDefender, string userDeckIdAttacker, string userDeckIdDefender, int userDpAttacker, int userDpDefender, int position, int battleStartDpDefender, CancellationToken token);

	UniTask<NetworkGuildWarAction> GuildWarGodBattleBegan(string userIdAttacker, string userIdDefender, string userDeckIdAttacker, string userDeckIdDefender, int userDpAttacker, int userDpDefender, int position, int battleStartDpDefender, int userAltarHpDefender, int battleStartAltarHpDefender, CancellationToken token);

	UniTask<IReadOnlyList<NetworkGuildWarAction>> GuildWarBattleEmpty(string wardId, CancellationToken token);

	UniTask<NetworkRequestBase2<NetworkResultGuildWarBattleResult>> GuildWarBattleComplete(NetworkGuildWarAction guildWarAction, string defenderDeckId, List<string> defenderKilledCards, int cardsCount, int pointsAll, CancellationToken token);

	UniTask<NetworkRequestBase2<NetworkResultGuildWarGodBattleResult>> GuildWarGodBattleComplete(NetworkGuildWarAction guildWarAction, string defenderDeckId, int pointsAll, int altarDamageReceived, CancellationToken token);

	UniTask<IReadOnlyList<NetworkGuildWarLeaderboard>> GetGuildLeaderboard(int week, CancellationToken token);

	IEnumerable<NetworkGuildWarAction> GetGuildWarActions(string warId);

	NetworkGuildWarInfo GetGuildWarInfo(string warId);

	(int, int) GetGuildWarScore(string warId);

	int GetGuildWarBastionScore(string warId, ConfigEnums.GuildWarPosition bastion, bool isOffense);

	Dictionary<string, (NetworkGuildWarChampion, int)> GetGuildWarTopAttackers(string warId);

	Dictionary<string, (NetworkGuildWarChampion, int)> GetGuildWarTopDefenders(string warId);

	(BigNumber, int) CalculateUserDecksPower(NetworkUserInfo userInfo);

	UniTask UpdateChampions(List<string> userIds, bool autoChampions, CancellationToken token);

	bool IsCurrentWar(string warId);

	string GetGuildWarLogPopUpTitle(NetworkGuildWarInfo warInfo);

	string GetGuildWarStartDateString(NetworkGuildWarInfo warInfo);

	NetworkGuildInfo GetEnemyGuildInfo(string guildId);

	NetworkGuildInfo GetEnemyGuildInfoAtUserId(string userId);

	string GetWarEndTimeString(string warId);

	string GetNextWarStartTimeString();

	string GetPreviousWeekDateString();

	DateTime GetNextWarStartTime();

	IReadOnlyList<GuildWarDay> GetCurrentWeek();

	IReadOnlyList<GuildWarDay> GetPreviousWeek();

	NetworkGuildWarInfo? GetCurrentWar(bool isCheckEmptyWar = true);

	NetworkGuildWarInfo? GetWar(DateTime timeUtc);

	bool IsInWar();

	IEnumerable<NetworkGuildWarChampion> GetActiveChampions(string warId, string guildId);

	IEnumerable<NetworkGuildWarChampion> GetAllChampions(string warId, string guildId);

	IEnumerable<NetworkGuildWarChampion> GetPlanedActiveChampions();

	IEnumerable<NetworkGuildWarChampion> GetPlanedAllChampions();

	NetworkGuildWarChampion? GetPlanedSelfChampion();

	NetworkGuildWarChampion GetSelfChampion(string warId);

	NetworkGuildWarChampion? GetCurrentSelfChampion();

	void OpenGuildWarInfoPopUp(ConfigEnums.GuildWarLeague league = ConfigEnums.GuildWarLeague.None, bool showRules = false);

	void OpenGuildWarLogPopUp(string warId);

	void OpenGuildWarTopWarriorsPopUp(string warId);

	void OpenChampionsPopUp(string warId, string guildId, bool isPlanningState);

	bool IsCurrentWarChampion(string userId);

	IReadOnlyList<IGuildWarBastionInfo> GetBastionInfos(string warId, IConfigGuildWarMapLocation locationConfig, bool isDefense, IReadOnlyList<IGuildWarBastionInfo> lastData);

	IReadOnlyList<IGuildWarBastionInfo> GetBastionInfosNextWar(IConfigGuildWarMapLocation locationConfig, IReadOnlyList<IGuildWarBastionInfo> lastData);

	NetworkGuildWarChampion GetChampion(string warId, string userId);

	bool IsInFightAction(NetworkGuildWarAction action);

	bool IsDefenderDead(NetworkGuildWarAction action);

	void SetDisableNewWarAlert();

	int GetGuildWarsRewardsAlert();

	bool IsDailyReward(string warId);

	UniTask CheckDailyReward(CancellationToken token);

	UniTask<bool> CheckWeeklyReward(bool isAddRewards);

	UniTask ClaimWeeklyReward(NetworkGuildWarMetadataLeaderboard leaderboard, IReadOnlyList<IDataModelItem> loot);

	(int, int) CalculateDeckPower(NetworkUserInfo userInfo, bool isGodSlot);

	(int, int) CalculateAltarHealth(NetworkUserInfo userInfo);

	UniTask FillDecks(IEnumerable<NetworkGuildWarChampion> champions, bool attackDeck, CancellationToken token);

	bool IsLockMapLocation(ConfigEnums.GuildWarPosition warPosition, IEnumerable<NetworkGuildWarAction> actions);

	bool IsCaptureBastionBattleEmpty(string warId, int position);

	UniTask FillDecks(IReadOnlyList<IGuildWarBastionInfo> bastionInfos, CancellationToken token);

	int ConvertPosition(ConfigEnums.GuildWarPosition warPosition, int deckIndex);

	(ConfigEnums.GuildWarPosition, int) ConvertPosition(int position);

	UniTask<bool> SelectDeck(ConfigEnums.GuildWarPosition warPosition, int deckIndex, int slot, CancellationToken token);

	bool CheckAlreadyAttacked();

	bool IsAlreadyAttacked(IDeckCard deckCard);

	bool IsAlreadyAttacked(int deckIndex, ConfigEnums.DeckType deckType);

	bool CheckEnergy();

	int GetFilledDecksCount();

	DateTime GetTime();

	DateTime GetCurrentMonday(DateTime currentDate);

	string GetGuildWarDayOfWeekString(string dayOfWeek);
}
