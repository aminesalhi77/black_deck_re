using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Data;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Features;

public class FeatureRewards : FeatureBase, IFeatureUpdate, IFeature, IFeatureRewards
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CBlackDeck_002DIFeatureRewards_002DClaimActivityReward_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IReadOnlyList<IDataModelItem>> _003C_003Et__builder;

		public int index;

		public FeatureRewards _003C_003E4__this;

		public CancellationToken token;

		private ClaimActivityRewardRequest _003CclaimActivityRewardRequest_003E5__2;

		private UniTask<ClaimActivityRewardRequest>.Awaiter _003C_003Eu__1;

		private UniTask.Awaiter _003C_003Eu__2;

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
	private struct _003CBlackDeck_002DIFeatureRewards_002DClaimDailyReward_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IReadOnlyList<IDataModelItem>> _003C_003Et__builder;

		public CancellationToken token;

		private ClaimDailyRewardRequest _003CclaimDailyRewardRequest_003E5__2;

		private UniTask<ClaimDailyRewardRequest>.Awaiter _003C_003Eu__1;

		private UniTask.Awaiter _003C_003Eu__2;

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
	private struct _003CLoadActivityRewardTime_003Ed__48 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureRewards _003C_003E4__this;

		public CancellationToken token;

		private UniTask.Awaiter _003C_003Eu__1;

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

	private double _activityRewardTime;

	private long _activityRewardChangedCounter;

	private long _activityRewardSaveCounter;

	private const string ActivityRewardTimeKey = "ActivityRewardTime";

	private const int SaveActivityRewardSeconds = 5;

	[CompilerGenerated]
	private Action m_OnClaimDailyReward;

	[CompilerGenerated]
	private Action m_OnResetActivityRewards;

	[CompilerGenerated]
	private Action m_OnClaimActivityReward;

	[CompilerGenerated]
	private Action m_OnActivityRewardTimerChanged;

	[CompilerGenerated]
	private Action m_OnActivityRewardReady;

	int IFeatureRewards.DailyRewardsLineDays => 0;

	int IFeatureRewards.DailyRewardsBlockDays => 0;

	IReadOnlyList<IDataModelRewardDaily> IFeatureRewards.DailyRewards => null;

	int IFeatureRewards.CurrentDailyRewardDay => 0;

	bool IFeatureRewards.IsAvailableDailyReward => false;

	IReadOnlyList<IDataModelRewardActivity> IFeatureRewards.ActivityRewards => null;

	IReadOnlyList<IActivityRewardConfig> IFeatureRewards.ActivityRewardConfigs => null;

	public event Action OnClaimDailyReward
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

	public event Action OnResetActivityRewards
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

	public event Action OnClaimActivityReward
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

	public event Action OnActivityRewardTimerChanged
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

	public event Action OnActivityRewardReady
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

	private void InvokeClaimDailyReward()
	{
	}

	private void InvokeResetActivityRewards()
	{
	}

	private void InvokeClaimActivityReward()
	{
	}

	public override void OnInitialized()
	{
	}

	public override void OnDispose()
	{
	}

	[AsyncStateMachine(typeof(_003CBlackDeck_002DIFeatureRewards_002DClaimDailyReward_003Ed__35))]
	UniTask<IReadOnlyList<IDataModelItem>> IFeatureRewards.ClaimDailyReward(CancellationToken token)
	{
		return default;
	}

	public DateTime GetActivityRewardsResetTime()
	{
		return default;
	}

	TimeSpan IFeatureRewards.GetActivityRewardNextTime()
	{
		return default;
	}

	bool IFeatureRewards.IsAvailableActivityReward(int index)
	{
		return false;
	}

	int IFeatureRewards.GetActivityRewardCount()
	{
		return 0;
	}

	[AsyncStateMachine(typeof(_003CBlackDeck_002DIFeatureRewards_002DClaimActivityReward_003Ed__44))]
	UniTask<IReadOnlyList<IDataModelItem>> IFeatureRewards.ClaimActivityReward(int index, CancellationToken token)
	{
		return default;
	}

	UniTask<IReadOnlyList<IDataModelItem>> IFeatureRewards.ClaimActivityRewardNow(int index, CancellationToken token)
	{
		return default;
	}

	public void AddActiveRewardTime(TimeSpan timeSpan)
	{
	}

	public void OnUpdate(float deltaTime)
	{
	}

	[AsyncStateMachine(typeof(_003CLoadActivityRewardTime_003Ed__48))]
	private UniTask LoadActivityRewardTime(CancellationToken token)
	{
		return default;
	}

	private void SaveActivityRewardTime()
	{
	}

	public IReadOnlyList<IDataModelItem> MergeRewards(IReadOnlyList<IDataModelItem> rawRewards)
	{
		return null;
	}

	public IReadOnlyList<IDataModelItem> SortRewards(IReadOnlyList<IDataModelItem> rawRewards)
	{
		return null;
	}

	public IReadOnlyList<IDataModelItem> GenerateLoot(IReadOnlyList<IDataLootConfig> configs)
	{
		return null;
	}

	public IReadOnlyList<IDataModelItem> RemoveDisableInterstitialAds(IReadOnlyList<IDataModelItem> rewards)
	{
		return null;
	}

	public IReadOnlyList<IDataModelItem> GetRewardRankUp(int rank)
	{
		return null;
	}
}
