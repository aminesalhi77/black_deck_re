using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureGuildBoss : IFeature
{
	event Action OnGuildBossesStateChanged;

	event Action<ConfigEnums.GuildBossType, ConfigEnums.GuildBossDifficulty> OnGuildBossChestClaimed;

	List<NetworkGuildBossRevision> GetRevisions();

	int GetRevision(IConfigGuildBoss bossConfig);

	bool IsActiveState(IConfigGuildBoss bossConfig);

	bool IsOpenState(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty guildBossDifficulty);

	TimeSpan GetTimerTimeSpan();

	TimeSpan GetTimerTimeSpan(IConfigGuildBoss bossConfig);

	IConfigGuildBoss GetActiveGuildBoss();

	long GetReceivedDamage(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty guildBossDifficulty);

	long GetUserDamage(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty guildBossDifficulty);

	int GetChestCount(IConfigGuildBoss bossConfig);

	int GetAlerts();

	string GetChestActive(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty guildBossDifficulty);

	bool CheckEnergy();

	int GetEnergyCost();

	bool IsAlreadyAttacked(string cardId);

	bool IsAlreadyAttacked(int deckIndex);

	bool CheckAlreadyAttacked();

	UniTask<(IDataModelGuildBossChest, IReadOnlyList<IDataModelItem>)> ChestClaim(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty guildBossDifficulty, CancellationToken token);

	UniTask<long> SendDamage(IConfigGuildBoss guildBoss, IConfigGuildBossDifficulty guildBossDifficulty, long damage, CancellationToken token);

	UniTask<IReadOnlyList<UserDamageInfo>> GetTopUsers(IConfigGuildBoss guildBoss, IConfigGuildBossDifficulty guildBossDifficulty, CancellationToken token);

	bool IsUnlockedShow();

	void SetUnlockedShow();

	bool IsAlert();

	void DisableAlert();

	int GetAttackedCount(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty guildBossDifficulty);

	NetworkGuildBossDifficultyUserAttackedLast GetUserAttackedLast(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty guildBossDifficulty);
}
