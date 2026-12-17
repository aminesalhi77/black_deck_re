using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Network;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Feature.BillingService;

public class PurchaseInventory
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CConsumeItem_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NetworkInventoryItem item;

		public CancellationToken cancellationToken;

		private UniTask<NetworkRequestBase2<NetworkResultConsumeItem>>.Awaiter _003C_003Eu__1;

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
	private struct _003CUpdateInventory_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PurchaseInventory _003C_003E4__this;

		public CancellationToken cancellationToken;

		private NetworkRequestBase2<NetworkResultInventory> _003CrequestInventory_003E5__2;

		private UniTask<NetworkRequestBase2<NetworkResultInventory>>.Awaiter _003C_003Eu__1;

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

	private readonly INetwork _network;

	private List<NetworkInventoryItem>? _inventory;

	public IReadOnlyList<NetworkInventoryItem>? Inventory => null;

	public PurchaseInventory(INetwork network)
	{
	}

	[AsyncStateMachine(typeof(_003CUpdateInventory_003Ed__5))]
	public UniTask UpdateInventory(CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CConsumeItem_003Ed__6))]
	public UniTask ConsumeItem(NetworkInventoryItem item, CancellationToken cancellationToken)
	{
		return default;
	}

	public NetworkInventoryItem GetInventoryItemByTransactionId(string transactionId)
	{
		return null;
	}
}
