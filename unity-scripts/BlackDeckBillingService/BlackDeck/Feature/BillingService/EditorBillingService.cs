using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using SayKitInternal;

namespace BlackDeck.Feature.BillingService;

public class EditorBillingService : IBillingService
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CPurchaseProductAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int delay;

		public EditorBillingService _003C_003E4__this;

		public SKPurchasedProduct product;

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

	private const string CurrencyCode = "USD";

	private readonly IInAppProductsConfig _inAppProductsConfig;

	private readonly List<SKPurchasedProduct> _notConfirmedProducts;

	public bool IsDebug => false;

	public EditorBillingService(IInAppProductsConfig inAppProductsConfig)
	{
	}

	public void GetAvailableProducts(SKProductInfo[] productInfos, Action<SKProduct[], SKBillingError> onAvailableProductsFetched)
	{
	}

	public void PurchaseProduct(SKProductInfo productInfo, Action<bool, SKPurchasedProduct, SKBillingError> onPurchaseProductCompleted, SKPurchaseOptions options = null, string offer = null, string placement = null)
	{
	}

	public void ConfirmPurchase(SKPurchasedProduct purchasedProduct, Action<bool, SKBillingError> onConfirmProductCompleted)
	{
	}

	public void GetPurchasedProducts(Action<string[], SKInAppSubscription[], SKBillingError> onPurchasedProductsFetched)
	{
	}

	public void GetNonConfirmedProducts(Action<SKPurchasedProduct[], SKBillingError> onNonConfirmedProductsFetched)
	{
	}

	public void RestorePurchases(Action<string[], SKInAppSubscription[], SKBillingError> onRestorePurchasesCompleted)
	{
	}

	[AsyncStateMachine(typeof(_003CPurchaseProductAsync_003Ed__12))]
	private UniTask PurchaseProductAsync(SKPurchasedProduct product, int delay)
	{
		return default;
	}
}
