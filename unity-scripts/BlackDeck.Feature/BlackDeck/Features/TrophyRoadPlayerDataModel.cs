using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Features;

public class TrophyRoadPlayerDataModel : ITrophyRoadPlayerDataModel
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CClaimBonusRequestAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<DataTrophyRoadClaimBonusRequest> _003C_003Et__builder;

		public TrophyRoadPlayerDataModel _003C_003E4__this;

		public DataTrophyRoadClaimBonusRequest request;

		private UniTask<DataTrophyRoadClaimBonusRequest>.Awaiter _003C_003Eu__1;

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
	private struct _003CUpdateRequestAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<DataTrophyRoadUpdateRequest> _003C_003Et__builder;

		public TrophyRoadPlayerDataModel _003C_003E4__this;

		public DataTrophyRoadUpdateRequest request;

		private UniTask<DataTrophyRoadUpdateRequest>.Awaiter _003C_003Eu__1;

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

	private IData _data;

	private ITrophyRoadConfigProvider _configProvider;

	private IFeatureMissions _featureMissions;

	public TrophyRoadPlayerDataModel(IData data, ITrophyRoadConfigProvider configProvider)
	{
	}

	public IDataModelMission GetMissionData(string missionId)
	{
		return null;
	}

	public int GetEventPoints(string trophyRoadId)
	{
		return 0;
	}

	public int GetBonusRewardsCount(string trophyRoadId)
	{
		return 0;
	}

	[AsyncStateMachine(typeof(_003CUpdateRequestAsync_003Ed__7))]
	public UniTask<DataTrophyRoadUpdateRequest> UpdateRequestAsync(DataTrophyRoadUpdateRequest request)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CClaimBonusRequestAsync_003Ed__8))]
	public UniTask<DataTrophyRoadClaimBonusRequest> ClaimBonusRequestAsync(DataTrophyRoadClaimBonusRequest request)
	{
		return default;
	}
}
