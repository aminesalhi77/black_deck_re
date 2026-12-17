using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Features;

public class FeatureGuildBoss : FeatureBase, IFeatureGuildBoss, IFeature
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CChestClaim_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<(IDataModelGuildBossChest chestData, IReadOnlyList<IDataModelItem> rewards)> _003C_003Et__builder;

		public FeatureGuildBoss _003C_003E4__this;

		public IConfigGuildBoss bossConfig;

		public IConfigGuildBossDifficulty guildBossDifficulty;

		public CancellationToken token;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private UniTask<DataRequestGuildBossChestClaim>.Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CGetTopUsers_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IReadOnlyList<UserDamageInfo>> _003C_003Et__builder;

		public FeatureGuildBoss _003C_003E4__this;

		public IConfigGuildBoss guildBoss;

		public IConfigGuildBossDifficulty guildBossDifficulty;

		public CancellationToken token;

		private UniTask<BlackDeck.Network.NetworkRequestBase2<NetworkResultGuildBossUsersDamage>>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CGuildBossesStateChangedAsync_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureGuildBoss _003C_003E4__this;

		public CancellationToken token;

		private UniTask<DataRequestGuildBossesStateChanged>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSendDamage_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<long> _003C_003Et__builder;

		public FeatureGuildBoss _003C_003E4__this;

		public IConfigGuildBoss guildBoss;

		public IConfigGuildBossDifficulty guildBossDifficulty;

		public long damage;

		public CancellationToken token;

		private int _003Crevision_003E5__2;

		private UniTask<BlackDeck.Network.NetworkRequestBase2<NetworkResultGuildBossAddDamage>>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[CompilerGenerated]
	private Action m_OnGuildBossesStateChanged;

	[CompilerGenerated]
	private Action<ConfigEnums.GuildBossType, ConfigEnums.GuildBossDifficulty> m_OnGuildBossChestClaimed;

	private IFeatureGuilds _featureGuilds;

	private IFeatureTimer _featureTimer;

	private IFeatureDecks _featureDecks;

	private INetworkBackendGuildsApi _backendGuildsApi;

	public event Action OnGuildBossesStateChanged
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event Action<ConfigEnums.GuildBossType, ConfigEnums.GuildBossDifficulty> OnGuildBossChestClaimed
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public override void OnInitialized()
	{
	}

	public bool IsSupportGuilds()
	{
		return false;
	}

	public List<NetworkGuildBossRevision> GetRevisions()
	{
		return null;
	}

	public int GetRevision(IConfigGuildBoss bossConfig)
	{
		return 0;
	}

	public bool IsActiveState(IConfigGuildBoss bossConfig)
	{
		return false;
	}

	public bool IsOpenState(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty guildBossDifficulty)
	{
		return false;
	}

	public TimeSpan GetTimerTimeSpan()
	{
		return default;
	}

	public TimeSpan GetTimerTimeSpan(IConfigGuildBoss bossConfig)
	{
		return default;
	}

	public IConfigGuildBoss GetActiveGuildBoss()
	{
		return null;
	}

	public long GetReceivedDamage(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty guildBossDifficulty)
	{
		return 0L;
	}

	public long GetUserDamage(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty guildBossDifficulty)
	{
		return 0L;
	}

	public int GetChestCount(IConfigGuildBoss bossConfig)
	{
		return 0;
	}

	public int GetAlerts()
	{
		return 0;
	}

	public string GetChestActive(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty guildBossDifficulty)
	{
		return null;
	}

	public bool CheckEnergy()
	{
		return false;
	}

	public int GetEnergyCost()
	{
		return 0;
	}

	public bool IsAlreadyAttacked(string cardId)
	{
		return false;
	}

	public bool CheckAlreadyAttacked()
	{
		return false;
	}

	public bool IsAlreadyAttacked(int deckIndex)
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CChestClaim_003Ed__29))]
	public UniTask<(IDataModelGuildBossChest, IReadOnlyList<IDataModelItem>)> ChestClaim(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty guildBossDifficulty, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CSendDamage_003Ed__30))]
	public UniTask<long> SendDamage(IConfigGuildBoss guildBoss, IConfigGuildBossDifficulty guildBossDifficulty, long damage, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CGetTopUsers_003Ed__31))]
	public UniTask<IReadOnlyList<UserDamageInfo>> GetTopUsers(IConfigGuildBoss guildBoss, IConfigGuildBossDifficulty guildBossDifficulty, CancellationToken token)
	{
		return default;
	}

	public bool IsUnlockedShow()
	{
		return false;
	}

	public void SetUnlockedShow()
	{
	}

	public bool IsAlert()
	{
		return false;
	}

	public void DisableAlert()
	{
	}

	public int GetAttackedCount(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty guildBossDifficulty)
	{
		return 0;
	}

	public NetworkGuildBossDifficultyUserAttackedLast GetUserAttackedLast(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty guildBossDifficulty)
	{
		return null;
	}

	private int GetStartCircleSeconds(IConfigGuildBoss bossConfig)
	{
		return 0;
	}

	private void OnTimerUpdated()
	{
	}

	private List<(ConfigEnums.GuildBossType, int, bool, List<(ConfigEnums.GuildBossDifficulty, bool)>)> GetBossesState()
	{
		return null;
	}

	private void CheckGuildBossesState()
	{
	}

	[AsyncStateMachine(typeof(_003CGuildBossesStateChangedAsync_003Ed__42))]
	private UniTask GuildBossesStateChangedAsync(CancellationToken token)
	{
		return default;
	}
}
