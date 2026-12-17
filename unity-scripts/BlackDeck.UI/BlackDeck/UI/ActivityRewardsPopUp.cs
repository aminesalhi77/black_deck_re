using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class ActivityRewardsPopUp : AnimationTopBarBaseWindow<WindowData>
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CClaimReward_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityRewardsPopUp _003C_003E4__this;

		public IDataModelItem item;

		public CancellationToken token;

		private UniTask<IReadOnlyList<IDataModelItem>>.Awaiter _003C_003Eu__1;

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
	private struct _003CGetRewardNow_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityRewardsPopUp _003C_003E4__this;

		public RectTransform rectTransform;

		public int index;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private UniTask<IReadOnlyList<IDataModelItem>>.Awaiter _003C_003Eu__2;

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
	private TMP_Text timerText;

	[SerializeField]
	private TMP_Text resetText;

	[SerializeField]
	private Transform rewardsRoot;

	private IFeatureRewards _featureRewards;

	private IFeatureAdRewards _featureAdRewards;

	private readonly List<DailyRewardItem> _rewards;

	private TimeSpan _nextTime;

	private UniTask _claim;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override bool IsDataCanBeNull => false;

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	private void UpdateRewards()
	{
	}

	private void UpdateAdBubble()
	{
	}

	private void UpdateTopPanel()
	{
	}

	private void UpdateTimer()
	{
	}

	private void Update()
	{
	}

	private void ShowReward(IReadOnlyList<IDataModelItem> items)
	{
	}

	private int GetRewardIndex(IDataModelItem item)
	{
		return 0;
	}

	[AsyncStateMachine(typeof(_003CClaimReward_003Ed__21))]
	private UniTask ClaimReward(IDataModelItem item, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CGetRewardNow_003Ed__22))]
	private UniTask GetRewardNow(RectTransform rectTransform, int index)
	{
		return default;
	}
}
