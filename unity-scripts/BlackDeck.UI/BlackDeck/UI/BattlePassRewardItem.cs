using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

namespace BlackDeck.UI;

public class BattlePassRewardItem : GameItem
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CClaimProcess_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattlePassRewardItem _003C_003E4__this;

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

	private IFeatureBattlePass _featureBattlePass;

	private IDataModelMission _mission;

	private int _level;

	private bool _isLockedByLevel;

	private bool _isLockedByPass;

	private UniTask _claimReward;

	public void Setup(IDataModelMission mission, int level)
	{
	}

	public virtual void OnButtonTap()
	{
	}

	[AsyncStateMachine(typeof(_003CClaimProcess_003Ed__12))]
	private UniTask ClaimProcess(CancellationToken token)
	{
		return default;
	}
}
