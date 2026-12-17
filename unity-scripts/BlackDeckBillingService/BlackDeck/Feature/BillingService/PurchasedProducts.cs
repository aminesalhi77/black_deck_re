using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using SayKitInternal;

namespace BlackDeck.Feature.BillingService;

public class PurchasedProducts
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass2_0
	{
		public bool isWaiting;

		public SKInAppSubscription[] result;

		internal void _003CGetSubscriptions_003Eb__0(string[] productIds, SKInAppSubscription[] subscriptions, SKBillingError error)
		{
		}

		internal bool _003CGetSubscriptions_003Eb__1()
		{
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass3_0
	{
		public bool isWaiting;

		public SKPurchasedProduct[] result;

		internal void _003CGetNonConfirmedProducts_003Eb__0(SKPurchasedProduct[] products, SKBillingError error)
		{
		}

		internal bool _003CGetNonConfirmedProducts_003Eb__1()
		{
			return false;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CGetNonConfirmedProducts_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<SKPurchasedProduct[]> _003C_003Et__builder;

		public PurchasedProducts _003C_003E4__this;

		public CancellationToken cancellationToken;

		private _003C_003Ec__DisplayClass3_0 _003C_003E8__1;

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
	private struct _003CGetSubscriptions_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<SKInAppSubscription[]> _003C_003Et__builder;

		public PurchasedProducts _003C_003E4__this;

		public CancellationToken cancellationToken;

		private _003C_003Ec__DisplayClass2_0 _003C_003E8__1;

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

	private readonly IBillingService _billingService;

	public PurchasedProducts(IBillingService billingService)
	{
	}

	[AsyncStateMachine(typeof(_003CGetSubscriptions_003Ed__2))]
	public UniTask<SKInAppSubscription[]> GetSubscriptions(CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CGetNonConfirmedProducts_003Ed__3))]
	public UniTask<SKPurchasedProduct[]> GetNonConfirmedProducts(CancellationToken cancellationToken)
	{
		return default;
	}
}
