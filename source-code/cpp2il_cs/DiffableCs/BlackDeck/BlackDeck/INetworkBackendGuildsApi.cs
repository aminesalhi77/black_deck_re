namespace BlackDeck;

[NullableContext(1)]
public interface INetworkBackendGuildsApi
{

	public NetworkRequestBase2<NetworkResultFragmentsHelp> RequestFragmentsHelp(int maxFragmentsCount, string cardId, string currentMessageId, NetworkContext context) { }

	public NetworkRequestBase2<NetworkResultFragmentsSendHelp> RequestFragmentsSendHelp(string targetUser, string messageId, int count, int addExp, NetworkContext context) { }

	public NetworkRequestBase2<NetworkResultGetGuildLeaderboard> RequestGetGuildLeaderboard(int week, string guildShard, NetworkContext context) { }

	public NetworkRequestBase2<NetworkResultEmpty> RequestGuildAddExp(int addExp, int maxExp, NetworkContext context) { }

	public NetworkRequestBase2<NetworkResultEmpty> RequestGuildAnnouncementUpdate(string message, NetworkContext context) { }

	public NetworkRequestBase2<NetworkResultGuildAutoJoin> RequestGuildAutoJoin(string language, NetworkContext context) { }

	public NetworkRequestBase2<NetworkResultGuildBossAddDamage> RequestGuildBossAddDamage(GuildBossType type, GuildBossDifficulty difficulty, long damage, int maxHp, int revision, NetworkContext context) { }

	public NetworkRequestBase2<NetworkResultGuildBossUsersDamage> RequestGuildBossUsersDamage(GuildBossType type, GuildBossDifficulty difficulty, int revision, NetworkContext context) { }

	public NetworkRequestBase2<NetworkResultGuildCreate> RequestGuildCreate(string name, string description, string avatarUrl, bool isOpen, int minRank, string language, int maxCount, int shard, NetworkContext context) { }

	public NetworkRequestBase2<NetworkResultEmpty> RequestGuildEdit(string name, string description, string avatarUrl, bool isOpen, int minRank, string language, int maxCount, NetworkContext context) { }

	public NetworkRequestBase2<NetworkResultGuildInfo> RequestGuildInfo(string guildId, List<NetworkGuildBossRevision> revisions, bool disableSendWars, NetworkContext context) { }

	public NetworkRequestBase2<NetworkResultEmpty> RequestGuildJoinAccept(string userId, string messageId, NetworkContext context) { }

	public NetworkRequestBase2<NetworkResultEmpty> RequestGuildJoinReject(string userId, string messageId, long banDuration, NetworkContext context) { }

	public NetworkRequestBase2<NetworkResultGuildJoin> RequestGuildJoinRequest(string guildId, string requestMessage, NetworkContext context) { }

	public NetworkRequestBase2<NetworkResultGuildInfo> RequestGuildLeave(NetworkContext context) { }

	public NetworkRequestBase2<NetworkResultUserInfo> RequestGuildNextLeaderInfo(NetworkContext context) { }

	public NetworkRequestBase2<NetworkResultGuildSearch> RequestGuildSearch(string nameFilter, Nullable<Boolean> isOpen, string language, int limit, string cursor, NetworkContext context) { }

	public NetworkRequestBase2<NetworkResultEmpty> RequestGuildUserDemote(string userId, long banDuration, bool clearMessages, NetworkContext context) { }

	public NetworkRequestBase2<NetworkResultEmpty> RequestGuildUserPromote(string userId, NetworkContext context) { }

	public NetworkRequestBase2<NetworkResultGuildWarBattleResult> RequestGuildWarBattleBegan(string warId, string userIdAttacker, string userIdDefender, string userDeckIdAttacker, string userDeckIdDefender, int userDpAttacker, int userDpDefender, int position, string attackGuildId, int attackCooldown, int battleStartDpDefender, NetworkContext context) { }

	public NetworkRequestBase2<NetworkResultGuildWarBattleResult> RequestGuildWarBattleComplete(NetworkGuildWarAction guildWarAction, string defenderDeckId, List<String> defenderKilledCards, int cardsCount, int pointsAll, NetworkContext context) { }

	public NetworkRequestBase2<NetworkResultGuildWarBattleEmptyResult> RequestGuildWarBattleEmpty(string warId, List<NetworkGuildWarAction> actions, NetworkContext context) { }

	public NetworkRequestBase2<NetworkResultEmpty> RequestGuildWarChampionsUpdate(List<String> userIds, bool autoChampions, NetworkContext context) { }

	public NetworkRequestBase2<NetworkResultEmpty> RequestGuildWarChampionUpdatePosition(int deckPosition0, int deckPosition1, int deckPosition2, int deckPositionGod0, NetworkContext context) { }

	public NetworkRequestBase2<NetworkResultGuildWarBattleResult> RequestGuildWarGodBattleBegan(string warId, string userIdAttacker, string userIdDefender, string userDeckIdAttacker, string userDeckIdDefender, int userDpAttacker, int userDpDefender, int position, string attackGuildId, int attackCooldown, int battleStartDpDefender, int userAltarHpDefender, int battleStartAltarHpDefender, NetworkContext context) { }

	public NetworkRequestBase2<NetworkResultGuildWarGodBattleResult> RequestGuildWarGodBattleComplete(NetworkGuildWarAction guildWarAction, string defenderDeckId, int pointsAll, int altarDamageReceived, NetworkContext context) { }

	public NetworkRequestBase2<NetworkResultJoinChat> RequestJoinChat(string guildId, NetworkContext context) { }

	public NetworkRequestBase2<NetworkResultListChannelMessages> RequestListChannelMessages(string channelId, int limit, bool forward, string cursor, NetworkContext context) { }

	public NetworkRequestBase2<NetworkResultRemoveFragmentsHelp> RequestRemoveFragmentsHelp(string messageId, NetworkContext context) { }

	public NetworkRequestBase2<NetworkResultEmpty> RequestSendChatMessage(string message, NetworkContext context) { }

}

