namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureGuildBoss : IFeature
{

	public event Action<GuildBossType, GuildBossDifficulty> OnGuildBossChestClaimed
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action OnGuildBossesStateChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnGuildBossChestClaimed(Action<GuildBossType, GuildBossDifficulty> value) { }

	[CompilerGenerated]
	public void add_OnGuildBossesStateChanged(Action value) { }

	public bool CheckAlreadyAttacked() { }

	public bool CheckEnergy() { }

	public UniTask<ValueTuple`2<IDataModelGuildBossChest, IReadOnlyList`1<IDataModelItem>>> ChestClaim(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty guildBossDifficulty, CancellationToken token) { }

	public void DisableAlert() { }

	public IConfigGuildBoss GetActiveGuildBoss() { }

	public int GetAlerts() { }

	public int GetAttackedCount(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty guildBossDifficulty) { }

	public string GetChestActive(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty guildBossDifficulty) { }

	public int GetChestCount(IConfigGuildBoss bossConfig) { }

	public int GetEnergyCost() { }

	public long GetReceivedDamage(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty guildBossDifficulty) { }

	public int GetRevision(IConfigGuildBoss bossConfig) { }

	public List<NetworkGuildBossRevision> GetRevisions() { }

	public TimeSpan GetTimerTimeSpan() { }

	public TimeSpan GetTimerTimeSpan(IConfigGuildBoss bossConfig) { }

	public UniTask<IReadOnlyList`1<UserDamageInfo>> GetTopUsers(IConfigGuildBoss guildBoss, IConfigGuildBossDifficulty guildBossDifficulty, CancellationToken token) { }

	public NetworkGuildBossDifficultyUserAttackedLast GetUserAttackedLast(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty guildBossDifficulty) { }

	public long GetUserDamage(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty guildBossDifficulty) { }

	public bool IsActiveState(IConfigGuildBoss bossConfig) { }

	public bool IsAlert() { }

	public bool IsAlreadyAttacked(int deckIndex) { }

	public bool IsAlreadyAttacked(string cardId) { }

	public bool IsOpenState(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty guildBossDifficulty) { }

	public bool IsUnlockedShow() { }

	[CompilerGenerated]
	public void remove_OnGuildBossChestClaimed(Action<GuildBossType, GuildBossDifficulty> value) { }

	[CompilerGenerated]
	public void remove_OnGuildBossesStateChanged(Action value) { }

	public UniTask<Int64> SendDamage(IConfigGuildBoss guildBoss, IConfigGuildBossDifficulty guildBossDifficulty, long damage, CancellationToken token) { }

	public void SetUnlockedShow() { }

}

