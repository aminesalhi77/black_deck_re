using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

namespace BlackDeck.UI;

public class TrophyRoadRewardItem : GameItem
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CClaimProcess_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrophyRoadRewardItem _003C_003E4__this;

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

	[SerializeField]
	private GameObject notification;

	[SerializeField]
	private GameObject claimButton;

	[SerializeField]
	private GameObject checkObject;

	[SerializeField]
	private GameObject lockObject;

	[SerializeField]
	private ParticleSystem particleSystem;

	private IConfigLiveOpsEvent _config;

	private int _index;

	private IDataModelMission _missionData;

	private UniTask _claimReward;

	private IFeatureTrophyRoad _featureTrophyRoad;

	public override void OnCreate()
	{
	}

	public void Setup(IConfigLiveOpsEvent configTrophyRoad, int index, IDataModelMission mission)
	{
	}

	public virtual void OnButtonTap()
	{
	}

	[AsyncStateMachine(typeof(_003CClaimProcess_003Ed__13))]
	private UniTask ClaimProcess(CancellationToken token)
	{
		return default;
	}
}
