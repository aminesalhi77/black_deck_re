using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Data;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

namespace BlackDeck.Features;

public class FeatureLuckyBoard : FeatureBase, IFeatureLuckyBoard, IFeature
{
	private class LuckyBoardItemView : IGameItemWeight
	{
		public float Weight { get; private set; }

		public IDataLootConfig Item { get; }

		public void SetWeight(float newWeight)
		{
		}

		public LuckyBoardItemView(IGameItemWeight data)
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass22_0
	{
		public FeatureLuckyBoard _003C_003E4__this;

		public int rewardId;

		internal bool _003CApplyLoot_003Eb__0(IGameItemWeight x)
		{
			return false;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CApplyLoot_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<DataRequestLuckyBoardSpinResult> _003C_003Et__builder;

		public FeatureLuckyBoard _003C_003E4__this;

		public int rewardId;

		public CancellationToken token;

		private _003C_003Ec__DisplayClass22_0 _003C_003E8__1;

		private UniTask<DataRequestLuckyBoardSpin>.Awaiter _003C_003Eu__1;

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
	private struct _003CSpin_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<int> _003C_003Et__builder;

		public FeatureLuckyBoard _003C_003E4__this;

		public RectTransform rectTransform;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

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
	private struct _003CTryShowLuckyBord_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureLuckyBoard _003C_003E4__this;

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

	private const int SLOTS_COUNT = 9;

	private readonly List<IGameItemWeight> _items;

	private readonly List<IGameItemWeight> _itemsView;

	private ILootPackage _lootPackage;

	private IFeatureAdRewards _featureAdRewards;

	private int _spinCounter;

	private string _luckyBoardGuid;

	public bool IsFreeSpin => false;

	public IReadOnlyList<IGameItemWeight> Items => null;

	public int BestRewardId { get; private set; }

	public override void OnInitialized()
	{
	}

	public override void OnDispose()
	{
	}

	private void TriggeredHandler(IEventBase eventBase)
	{
	}

	public void Triggered(string packId)
	{
	}

	[AsyncStateMachine(typeof(_003CTryShowLuckyBord_003Ed__20))]
	public UniTask TryShowLuckyBord(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CSpin_003Ed__21))]
	public UniTask<int> Spin(RectTransform rectTransform, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CApplyLoot_003Ed__22))]
	public UniTask<DataRequestLuckyBoardSpinResult> ApplyLoot(int rewardId, CancellationToken token)
	{
		return default;
	}

	private void UpdateRewards()
	{
	}

	private void RemoveRewardAt(int index)
	{
	}

	private int GetRandomReward(IReadOnlyList<IGameItemWeight> items)
	{
		return 0;
	}
}
