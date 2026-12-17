using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class LiveOpsEndedPopUp : BaseWindowWithData<LiveOpsWindowData>
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CClaimRewardsAsync_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LiveOpsEndedPopUp _003C_003E4__this;

		public string eventId;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CHideAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LiveOpsEndedPopUp _003C_003E4__this;

		public string eventId;

		public CancellationToken token;

		public bool animated;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003COnClaimButtonTapAsync_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LiveOpsEndedPopUp _003C_003E4__this;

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

	[Space]
	[SerializeField]
	private DownloadImage bannerImage;

	[Space]
	[SerializeField]
	private TMP_Text labelText;

	[SerializeField]
	private TMP_Text infoLabelText;

	[SerializeField]
	private TMP_Text infoText;

	[SerializeField]
	private TMP_Text leaderboardPlaceText;

	[Space]
	[SerializeField]
	private LootPanel lootPanel;

	[SerializeField]
	private GameObject claimButtonState;

	[SerializeField]
	private GameObject leaderboardButtonState;

	[SerializeField]
	private GameObject leaderboardPlaceState;

	[SerializeField]
	private RectTransform claimTransform;

	[SerializeField]
	private RectTransform leaderboardButtonTransform;

	[SerializeField]
	private LayoutElement leaderboardButtonLayoutElement;

	private IFeatureLiveOps _featureLiveOps;

	private IConfigLiveOpsEvent _liveOpsConfig;

	private IFeatureBattlePass _featureBattlePass;

	private IReadOnlyList<IDataModelItem> _loot;

	private bool _isClaimState;

	private bool _isOpen;

	private const float AnimationDuration = 0.5f;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	public override void Hide(bool animated = true)
	{
	}

	[AsyncStateMachine(typeof(_003CHideAsync_003Ed__25))]
	private UniTask HideAsync(bool animated, string eventId, CancellationToken token)
	{
		return default;
	}

	public override void OnBack()
	{
	}

	public void OnLeaderboardButtonTap()
	{
	}

	public void OnClaimButtonTap()
	{
	}

	[AsyncStateMachine(typeof(_003COnClaimButtonTapAsync_003Ed__29))]
	private UniTask OnClaimButtonTapAsync(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CClaimRewardsAsync_003Ed__30))]
	private UniTask ClaimRewardsAsync(string eventId, CancellationToken token)
	{
		return default;
	}

	private void SetLoot(IReadOnlyList<IDataModelItem> loot)
	{
	}

	private void UpdateInfo()
	{
	}

	private void StartAnimation()
	{
	}
}
