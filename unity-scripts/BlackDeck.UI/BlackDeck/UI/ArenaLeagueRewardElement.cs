using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

internal sealed class ArenaLeagueRewardElement : BaseElement
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CClaimReward_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public ArenaLeagueRewardElement _003C_003E4__this;

		public CancellationToken token;

		private UniTask<LeagueReward>.Awaiter _003C_003Eu__1;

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

	[SerializeField]
	private DownloadImage rewardIcon;

	[SerializeField]
	private TMP_Text nameText;

	[SerializeField]
	private GameObject activeState;

	[SerializeField]
	private GameObject activeStateAndTop100;

	[SerializeField]
	private GameObject nameState;

	[SerializeField]
	private GameObject readyState;

	[SerializeField]
	private GameObject top100InactiveState;

	private IFeatureArena _featureArena;

	private IFeatureMail _featureMail;

	private DataTypes.Leagues _leagueId;

	private bool _isClaiming;

	internal void Setup(IConfigArenaLeague leagueCfg)
	{
	}

	public void OnRewardButtonClick()
	{
	}

	[AsyncStateMachine(typeof(_003CClaimReward_003Ed__13))]
	private UniTaskVoid ClaimReward(CancellationToken token)
	{
		return default;
	}

	public override void ResetElement()
	{
	}
}
