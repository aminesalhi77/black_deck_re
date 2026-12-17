using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Data;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Features;

public class FeatureMissions : FeatureBase, IFeatureMissions, IFeature
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CCheatCompleteMission_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string missionId;

		public CancellationToken token;

		private UniTask<MissionCheatCompleteRequest>.Awaiter _003C_003Eu__1;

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
	private sealed class _003CGetMissionsById_003Ed__26 : IEnumerable<IDataModelMission>, IEnumerable, IEnumerator<IDataModelMission>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private IDataModelMission _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private IEnumerable<string> missionsId;

		public IEnumerable<string> _003C_003E3__missionsId;

		public FeatureMissions _003C_003E4__this;

		private IEnumerator<string> _003C_003E7__wrap1;

		IDataModelMission IEnumerator<IDataModelMission>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CGetMissionsById_003Ed__26(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<IDataModelMission> IEnumerable<IDataModelMission>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CMissionsClaim_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IReadOnlyList<IDataModelItem>> _003C_003Et__builder;

		public IReadOnlyCollection<IDataModelMission> missions;

		public FeatureMissions _003C_003E4__this;

		public CancellationToken token;

		public int coinsFactor;

		public bool isRewardFromAd;

		private int _003ClootRandomSeed_003E5__2;

		private MissionClaimRequest _003Crequest_003E5__3;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private UniTask<MissionClaimRequest>.Awaiter _003C_003Eu__2;

		private UniTask.Awaiter _003C_003Eu__3;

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

	private IFeatureGuilds _featureGuilds;

	private IFeaturePlayer _featurePlayer;

	private DataFeatureMissions _dataFeatureMissions;

	[CompilerGenerated]
	private Action m_OnMissionsChanged;

	[CompilerGenerated]
	private Action<IConfigMission> m_OnMissionCompleted;

	public IEnumerable<IDataModelMission> NotClaimedMissions => null;

	public IEnumerable<IDataModelMission> NotCompleteMissions => null;

	public event Action OnMissionsChanged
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

	public event Action<IConfigMission> OnMissionCompleted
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

	public override void OnDispose()
	{
	}

	public void MissionCompleted(IEventBase eventBase)
	{
	}

	public UniTask<IReadOnlyList<IDataModelItem>> MissionClaim(DataTypes.MissionType group, string missionId, CancellationToken token, bool isRewardFromAd = false, int coinsFactor = 1)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CMissionsClaim_003Ed__17))]
	public UniTask<IReadOnlyList<IDataModelItem>> MissionsClaim(IReadOnlyCollection<IDataModelMission> missions, CancellationToken token, bool isRewardFromAd = false, int coinsFactor = 1)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CCheatCompleteMission_003Ed__18))]
	public UniTask CheatCompleteMission(DataTypes.MissionType group, string missionId, CancellationToken token)
	{
		return default;
	}

	public IEnumerable<IDataModelMission> GetMissions(Func<IDataModelMission, bool> predicate)
	{
		return null;
	}

	public IDataModelMission GetMission(Func<IDataModelMission, bool> predicate)
	{
		return null;
	}

	public bool IsMissionLock(DataTypes.MissionType type)
	{
		return false;
	}

	public void MissionRefresh()
	{
	}

	private void InvokeOnMissionsChanged()
	{
	}

	public int GetUnclaimedMissionsCount(DataTypes.MissionType missionType)
	{
		return 0;
	}

	public bool HasUnclaimedMissions(DataTypes.MissionType missionType)
	{
		return false;
	}

	[IteratorStateMachine(typeof(_003CGetMissionsById_003Ed__26))]
	private IEnumerable<IDataModelMission> GetMissionsById(IEnumerable<string> missionsId)
	{
		return null;
	}
}
