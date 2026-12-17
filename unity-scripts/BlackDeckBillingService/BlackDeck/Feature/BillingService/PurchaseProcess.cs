using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Data;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using SayKitInternal;

namespace BlackDeck.Feature.BillingService;

public class PurchaseProcess
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CConfirm_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PurchaseProcess _003C_003E4__this;

		public CancellationToken cancellationToken;

		private UniTask.Awaiter _003C_003Eu__1;

		private UniTask<DataRequestIAPClearPurchase>.Awaiter _003C_003Eu__2;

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
	private struct _003CProcessPurchaseValidate_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SKPurchasedProduct purchasedProduct;

		public PurchaseProcess _003C_003E4__this;

		public IInAppProductsConfig inAppProductsConfig;

		public CancellationToken token;

		private IapTransaction _003Ctransaction_003E5__2;

		private UniTask<BlackDeck.Network.NetworkRequestBase2<NetworkResultInventory>>.Awaiter _003C_003Eu__1;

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
	private struct _003CPurchase_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PurchaseProcess _003C_003E4__this;

		public CancellationToken cancellationToken;

		private UniTask<DataRequestIAPAddPurchase>.Awaiter _003C_003Eu__1;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CValidate_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PurchaseProcess _003C_003E4__this;

		public IInAppProductsConfig inAppProductsConfig;

		public CancellationToken cancellationToken;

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
	private struct _003CWaitWhileStatus_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PurchaseProcess _003C_003E4__this;

		public PurchaseProcessStatus status;

		public CancellationToken cancellationToken;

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

	public SKProductInfo ProductInfo { get; }

	public SKProduct Product { get; }

	public IReadOnlyList<IDataModelItem> Loot { get; }

	public string? PackId { get; }

	public string? OfferId { get; }

	public string ProductId { get; }

	public string PlacementId { get; }

	public SKPurchaseOptions Options { get; }

	public string? ErrorMessage { get; private set; }

	public PurchaseProcessStatus Status { get; private set; }

	public SKPurchasedProduct? PurchasedProduct { get; private set; }

	public PurchaseProcess(IBillingService billingService, SKProduct product, SKProductInfo productInfo, IReadOnlyList<IDataModelItem> loot, string? packId, string? offerId, string productId, string placementId, SKPurchaseOptions options)
	{
	}

	public PurchaseProcess(IBillingService billingService, SKProduct product, SKPurchasedProduct purchasedProduct, IReadOnlyList<IDataModelItem> loot, string packId, string? offerId, string productId)
	{
	}

	[AsyncStateMachine(typeof(_003CPurchase_003Ed__39))]
	public UniTask Purchase(CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CValidate_003Ed__40))]
	public UniTask Validate(IInAppProductsConfig? inAppProductsConfig, CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CConfirm_003Ed__41))]
	public UniTask Confirm(CancellationToken cancellationToken)
	{
		return default;
	}

	public void SetPurchasedProduct(SKPurchasedProduct product)
	{
	}

	private void OnPurchaseProductCompleted(bool isSuccess, SKPurchasedProduct purchasedProduct, SKBillingError error)
	{
	}

	[AsyncStateMachine(typeof(_003CProcessPurchaseValidate_003Ed__44))]
	private UniTask ProcessPurchaseValidate(SKPurchasedProduct purchasedProduct, IInAppProductsConfig? inAppProductsConfig, CancellationToken token)
	{
		return default;
	}

	private float GetPrice(string productId, IInAppProductsConfig? inAppProductsConfig)
	{
		return 0f;
	}

	private void OnPurchaseConfirmed(bool isSuccess, SKBillingError error)
	{
	}

	[AsyncStateMachine(typeof(_003CWaitWhileStatus_003Ed__47))]
	public UniTask WaitWhileStatus(PurchaseProcessStatus status, CancellationToken cancellationToken)
	{
		return default;
	}

	private DataPurchase GetDataPurchase()
	{
		return null;
	}

	private string GetStoreId()
	{
		return null;
	}

	private string PurchaseToString(SKPurchasedProduct? purchasedProduct)
	{
		return null;
	}
}
