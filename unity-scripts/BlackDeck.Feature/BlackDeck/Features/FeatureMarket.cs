using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Features;

public class FeatureMarket : FeatureBase, IFeatureMarket, IFeature
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CPurchaseReward_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Action onComplete;

		public int id;

		private UniTask<PurchaseMarketItemRequest>.Awaiter _003C_003Eu__1;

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
	private Action<int> m_OnSlotPurchase;

	[CompilerGenerated]
	private Action m_OnLootRefresh;

	public int GetRefreshPrice => 0;

	public TimeSpan GetRefreshTime => default;

	public bool IsCanBuyRefresh => false;

	public int SlotsCount => 0;

	public event Action<int> OnSlotPurchase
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

	public event Action OnLootRefresh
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

	private void OnSlotPurchased(IEventBase eventBase)
	{
	}

	private void OnLootRefreshed()
	{
	}

	public override void OnInitialized()
	{
	}

	public override void OnDispose()
	{
	}

	public void OnOpen()
	{
	}

	public void RefreshLoot(Action onComplete = null)
	{
	}

	public void PurchaseSlot(Action onComplete = null)
	{
	}

	[AsyncStateMachine(typeof(_003CPurchaseReward_003Ed__15))]
	public UniTask PurchaseReward(int id, Action onComplete = null)
	{
		return default;
	}

	public IConfigMarketSlot GetUnlockSlotPrice()
	{
		return null;
	}

	public bool IsLock(int id)
	{
		return false;
	}

	public bool IsPurchased(int id)
	{
		return false;
	}

	public bool IsCanUnlock(int id)
	{
		return false;
	}

	public IDataModelItem GetSlotItem(int id)
	{
		return null;
	}

	public int GetPriceItem(int id)
	{
		return 0;
	}

	public bool IsCanBuyItem(int id)
	{
		return false;
	}

	public bool IsCanBuySlot(int id)
	{
		return false;
	}

	public bool IsHaseResourceToBuy(int id)
	{
		return false;
	}

	public int GetFirstLockSlotId()
	{
		return 0;
	}
}
