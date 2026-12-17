using System.Collections.Generic;
using BlackDeck.Network;

namespace BlackDeck;

public interface INetworkBackendGuildsApi
{
	NetworkRequestBase2<NetworkResultGuildSearch> RequestGuildSearch(string nameFilter, bool? isOpen, string language, int limit, string cursor, NetworkContext context);

	NetworkRequestBase2<NetworkResultGuildCreate> RequestGuildCreate(string name, string description, string avatarUrl, bool isOpen, int minRank, string language, int maxCount, int shard, NetworkContext context);

	NetworkRequestBase2<NetworkResultGuildInfo> RequestGuildInfo(string guildId, List<NetworkGuildBossRevision> revisions, bool disableSendWars, NetworkContext context);

	NetworkRequestBase2<NetworkResultGuildAutoJoin> RequestGuildAutoJoin(string language, NetworkContext context);

	NetworkRequestBase2<NetworkResultGuildJoin> RequestGuildJoinRequest(string guildId, string requestMessage, NetworkContext context);

	NetworkRequestBase2<NetworkResultEmpty> RequestGuildJoinAccept(string userId, string messageId, NetworkContext context);

	NetworkRequestBase2<NetworkResultEmpty> RequestGuildJoinReject(string userId, string messageId, long banDuration, NetworkContext context);

	NetworkRequestBase2<NetworkResultEmpty> RequestGuildEdit(string name, string description, string avatarUrl, bool isOpen, int minRank, string language, int maxCount, NetworkContext context);

	NetworkRequestBase2<NetworkResultEmpty> RequestGuildUserPromote(string userId, NetworkContext context);

	NetworkRequestBase2<NetworkResultEmpty> RequestGuildUserDemote(string userId, long banDuration, bool clearMessages, NetworkContext context);

	NetworkRequestBase2<NetworkResultGuildInfo> RequestGuildLeave(NetworkContext context);

	NetworkRequestBase2<NetworkResultUserInfo> RequestGuildNextLeaderInfo(NetworkContext context);

	NetworkRequestBase2<NetworkResultEmpty> RequestGuildAnnouncementUpdate(string message, NetworkContext context);

	NetworkRequestBase2<NetworkResultJoinChat> RequestJoinChat(string guildId, NetworkContext context);

	NetworkRequestBase2<NetworkResultListChannelMessages> RequestListChannelMessages(string channelId, int limit, bool forward, string cursor, NetworkContext context);

	NetworkRequestBase2<NetworkResultEmpty> RequestSendChatMessage(string message, NetworkContext context);

	NetworkRequestBase2<NetworkResultFragmentsHelp> RequestFragmentsHelp(int maxFragmentsCount, string cardId, string currentMessageId, NetworkContext context);

	NetworkRequestBase2<NetworkResultFragmentsSendHelp> RequestFragmentsSendHelp(string targetUser, string messageId, int count, int addExp, NetworkContext context);

	NetworkRequestBase2<NetworkResultRemoveFragmentsHelp> RequestRemoveFragmentsHelp(string messageId, NetworkContext context);

	NetworkRequestBase2<NetworkResultGuildBossAddDamage> RequestGuildBossAddDamage(ConfigEnums.GuildBossType type, ConfigEnums.GuildBossDifficulty difficulty, long damage, int maxHp, int revision, NetworkContext context);

	NetworkRequestBase2<NetworkResultGuildBossUsersDamage> RequestGuildBossUsersDamage(ConfigEnums.GuildBossType type, ConfigEnums.GuildBossDifficulty difficulty, int revision, NetworkContext context);

	NetworkRequestBase2<NetworkResultEmpty> RequestGuildAddExp(int addExp, int maxExp, NetworkContext context);

	NetworkRequestBase2<NetworkResultGuildWarBattleResult> RequestGuildWarBattleBegan(string warId, string userIdAttacker, string userIdDefender, string userDeckIdAttacker, string userDeckIdDefender, int userDpAttacker, int userDpDefender, int position, string attackGuildId, int attackCooldown, int battleStartDpDefender, NetworkContext context);

	NetworkRequestBase2<NetworkResultGuildWarBattleResult> RequestGuildWarGodBattleBegan(string warId, string userIdAttacker, string userIdDefender, string userDeckIdAttacker, string userDeckIdDefender, int userDpAttacker, int userDpDefender, int position, string attackGuildId, int attackCooldown, int battleStartDpDefender, int userAltarHpDefender, int battleStartAltarHpDefender, NetworkContext context);

	NetworkRequestBase2<NetworkResultGuildWarBattleEmptyResult> RequestGuildWarBattleEmpty(string warId, List<NetworkGuildWarAction> actions, NetworkContext context);

	NetworkRequestBase2<NetworkResultGuildWarBattleResult> RequestGuildWarBattleComplete(NetworkGuildWarAction guildWarAction, string defenderDeckId, List<string> defenderKilledCards, int cardsCount, int pointsAll, NetworkContext context);

	NetworkRequestBase2<NetworkResultGuildWarGodBattleResult> RequestGuildWarGodBattleComplete(NetworkGuildWarAction guildWarAction, string defenderDeckId, int pointsAll, int altarDamageReceived, NetworkContext context);

	NetworkRequestBase2<NetworkResultGetGuildLeaderboard> RequestGetGuildLeaderboard(int week, string guildShard, NetworkContext context);

	NetworkRequestBase2<NetworkResultEmpty> RequestGuildWarChampionsUpdate(List<string> userIds, bool autoChampions, NetworkContext context);

	NetworkRequestBase2<NetworkResultEmpty> RequestGuildWarChampionUpdatePosition(int deckPosition0, int deckPosition1, int deckPosition2, int deckPositionGod0, NetworkContext context);
}
