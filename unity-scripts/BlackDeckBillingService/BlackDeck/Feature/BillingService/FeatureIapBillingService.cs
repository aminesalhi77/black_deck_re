using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Data;
using BlackDeck.Features;
using BlackDeck.UI;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using SayKitInternal;

namespace BlackDeck.Feature.BillingService;

public class FeatureIapBillingService : FeatureBase, IFeatureIAP, IFeature
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass49_0
	{
		public string offerId;

		internal bool _003CWasOfferPurchased_003Eb__0(NetworkInventoryItem x)
		{
			return false;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CApplyOffer_003Ed__57 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IReadOnlyList<IDataModelItem>> _003C_003Et__builder;

		public string offerId;

		public NetworkInventoryItem item;

		public CancellationToken cancellationToken;

		private OfferPurchaseRequest _003CapplyRequest_003E5__2;

		private UniTask<OfferPurchaseRequest>.Awaiter _003C_003Eu__1;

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
	private struct _003CApplyShopPack_003Ed__58 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IReadOnlyList<IDataModelItem>> _003C_003Et__builder;

		public FeatureIapBillingService _003C_003E4__this;

		public NetworkInventoryItem item;

		public CancellationToken cancellationToken;

		private PurchaseShopRewardRequest _003Crequest_003E5__2;

		private UniTask<PurchaseShopRewardRequest>.Awaiter _003C_003Eu__1;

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
	private struct _003CApplySubscription_003Ed__56 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IReadOnlyList<IDataModelItem>> _003C_003Et__builder;

		public string productId;

		public FeatureIapBillingService _003C_003E4__this;

		public CancellationToken cancellationToken;

		private UniTask<DataSubscriptionDailyBoostRequest>.Awaiter _003C_003Eu__1;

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
	private struct _003CCheckAllPurchases_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureIapBillingService _003C_003E4__this;

		public CancellationToken token;

		private SKPurchasedProduct[] _003CnotConfirmedProducts_003E5__2;

		private UniTask<SKPurchasedProduct[]>.Awaiter _003C_003Eu__1;

		private UniTask.Awaiter _003C_003Eu__2;

		private SKPurchasedProduct[] _003C_003E7__wrap2;

		private int _003C_003E7__wrap3;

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
	private struct _003CCheckInventoryCompensation_003Ed__53 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureIapBillingService _003C_003E4__this;

		public CancellationToken token;

		private IEnumerator<NetworkInventoryItem> _003C_003E7__wrap1;

		private NetworkInventoryItem _003CinventoryItem_003E5__3;

		private IReadOnlyList<IDataModelItem> _003Creward_003E5__4;

		private UniTask<IReadOnlyList<IDataModelItem>>.Awaiter _003C_003Eu__1;

		private UniTask<AddPurchaseRequest>.Awaiter _003C_003Eu__2;

		private UniTask.Awaiter _003C_003Eu__3;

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
	private struct _003CConfirmProduct_003Ed__48 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SKPurchasedProduct purchasedProduct;

		public FeatureIapBillingService _003C_003E4__this;

		public CancellationToken token;

		private SKProductInfo _003CproductInfo_003E5__2;

		private NetworkInventoryItem _003CinventoryItem_003E5__3;

		private PurchaseProcess _003Cprocess_003E5__4;

		private UniTask.Awaiter _003C_003Eu__1;

		private UniTask<IReadOnlyList<IDataModelItem>>.Awaiter _003C_003Eu__2;

		private UniTask<AddPurchaseRequest>.Awaiter _003C_003Eu__3;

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
	private sealed class _003CGetActiveSubscriptionProductId_003Ed__52 : IEnumerable<string>, IEnumerable, IEnumerator<string>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private string _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public FeatureIapBillingService _003C_003E4__this;

		private SKInAppSubscription[] _003C_003E7__wrap1;

		private int _003C_003E7__wrap2;

		string IEnumerator<string>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CGetActiveSubscriptionProductId_003Ed__52(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<string> IEnumerable<string>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003CGetSubscriptionsData_003Ed__50 : IEnumerable<SubscriptionIAPData>, IEnumerable, IEnumerator<SubscriptionIAPData>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private SubscriptionIAPData _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public FeatureIapBillingService _003C_003E4__this;

		private SKInAppSubscription[] _003C_003E7__wrap1;

		private int _003C_003E7__wrap2;

		SubscriptionIAPData IEnumerator<SubscriptionIAPData>.Current
		{
			[DebuggerHidden]
			get
			{
				return default;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CGetSubscriptionsData_003Ed__50(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<SubscriptionIAPData> IEnumerable<SubscriptionIAPData>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CNonConfirmedPurchaseReceivedAsync_003Ed__63 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureIapBillingService _003C_003E4__this;

		public CancellationToken token;

		private SKPurchasedProduct[] _003CnotConfirmedProducts_003E5__2;

		private UniTask<SKPurchasedProduct[]>.Awaiter _003C_003Eu__1;

		private UniTask.Awaiter _003C_003Eu__2;

		private SKPurchasedProduct[] _003C_003E7__wrap2;

		private int _003C_003E7__wrap3;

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
	private struct _003CPurchaseComplete_003Ed__66 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureIapBillingService _003C_003E4__this;

		public CancellationToken cancellationToken;

		public NetworkInventoryItem inventoryItem;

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
	private struct _003CRestorePurchases_003Ed__46 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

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
	private struct _003CRestoreSubscription_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureIapBillingService _003C_003E4__this;

		public CancellationToken token;

		private UniTask<SKInAppSubscription[]>.Awaiter _003C_003Eu__1;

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
	private struct _003CTryPurchaseProduct_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<PurchaseResult> _003C_003Et__builder;

		public IShopItemConfig packConfig;

		public FeatureIapBillingService _003C_003E4__this;

		public string offerId;

		public IReadOnlyList<IDataModelItem> loot;

		public CancellationToken token;

		private SelectorPaymentServicePopUp _003CselectorPaymentServicePopUp_003E5__2;

		private UniTask<PurchaseResult>.Awaiter _003C_003Eu__1;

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
	private struct _003CTryPurchaseProductInternal_003Ed__54 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<PurchaseResult> _003C_003Et__builder;

		public SelectorPaymentServicePopUp selector;

		public IReadOnlyList<IDataModelItem> loot;

		public SKProduct product;

		public FeatureIapBillingService _003C_003E4__this;

		public string shopItemId;

		public string offerId;

		public CancellationToken token;

		private SKProductInfo _003CproductInfo_003E5__2;

		private PurchaseProcess _003Cprocess_003E5__3;

		private Cysharp.Threading.Tasks.YieldAwaitable.Awaiter _003C_003Eu__1;

		private NetworkInventoryItem _003CinventoryItem_003E5__4;

		private UniTask.Awaiter _003C_003Eu__2;

		private UniTask<PurchaseResult>.Awaiter _003C_003Eu__3;

		private UniTask<IReadOnlyList<IDataModelItem>>.Awaiter _003C_003Eu__4;

		private UniTask<AddPurchaseRequest>.Awaiter _003C_003Eu__5;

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
	private struct _003CUpdatePaymentStatistics_003Ed__68 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureIapBillingService _003C_003E4__this;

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
	private struct _003CWasOfferPurchased_003Ed__49 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public string offerId;

		public FeatureIapBillingService _003C_003E4__this;

		public CancellationToken token;

		private _003C_003Ec__DisplayClass49_0 _003C_003E8__1;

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

	[CompilerGenerated]
	private Action<NetworkInventoryItem?>? m_OnProductPurchased;

	private readonly PriceFormat _priceFormat;

	private readonly Dictionary<string, SKPurchasedProduct> _transactionCache;

	private readonly List<PurchaseProcess> _purchaseProcesses;

	private SKInAppSubscription[]? _activeSubscriptions;

	private SubscriptionIAPData? _activeSessionSubscribe;

	private IFeatureApplication _featureApplication;

	private ExternalPaymentService _externalPaymentService;

	private PurchasedProducts _purchasedProducts;

	private PurchaseInventory _purchaseInventory;

	private IBillingService _billingService;

	private Dictionary<string, SKProduct>? _products;

	private Dictionary<string, SKProductInfo>? _productInfos;

	private int _iapInitTryCount;

	private bool? _isPurchaseReceiveRetry;

	public bool InPurchaseProcess { get; private set; }

	public bool IsInitialized => false;

	public bool IsInventoryLoaded => false;

	public bool IsSubscription => false;

	public bool IsSubscriptionCanceled => false;

	public bool IsSubscriptionDataReady { get; private set; }

	public IInAppProductsConfig? InAppProductsConfig { get; private set; }

	public event Action<NetworkInventoryItem?>? OnProductPurchased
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

	[AsyncStateMachine(typeof(_003CRestoreSubscription_003Ed__32))]
	public UniTask RestoreSubscription(CancellationToken token)
	{
		return default;
	}

	public override void OnInitialized()
	{
	}

	public override void OnDispose()
	{
	}

	public void Initialize(IInAppProductsConfig inAppProductsConfig)
	{
	}

	private void OnAvailableProductsFetched(SKProduct[] products, SKBillingError billingError)
	{
	}

	public IapTransaction GetTransaction(string productId)
	{
		return default;
	}

	public string GetOrderId(IapTransaction transaction)
	{
		return null;
	}

	public string GetProductPriceString(string productId, bool isIsoCurrencyCode = false)
	{
		return null;
	}

	public string GetDiscountPriceString(float discountValue, string productId)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CTryPurchaseProduct_003Ed__45))]
	public UniTask<PurchaseResult> TryPurchaseProduct(IShopItemConfig packConfig, IReadOnlyList<IDataModelItem> loot, string? offerId, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CRestorePurchases_003Ed__46))]
	public UniTask RestorePurchases(CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CCheckAllPurchases_003Ed__47))]
	public UniTask CheckAllPurchases(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CConfirmProduct_003Ed__48))]
	private UniTask ConfirmProduct(SKPurchasedProduct purchasedProduct, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CWasOfferPurchased_003Ed__49))]
	public UniTask<bool> WasOfferPurchased(string offerId, CancellationToken token)
	{
		return default;
	}

	[IteratorStateMachine(typeof(_003CGetSubscriptionsData_003Ed__50))]
	public IEnumerable<SubscriptionIAPData> GetSubscriptionsData()
	{
		return null;
	}

	public void CancelSubscription(IReadOnlyList<string> productPriority)
	{
	}

	[IteratorStateMachine(typeof(_003CGetActiveSubscriptionProductId_003Ed__52))]
	public IEnumerable<string> GetActiveSubscriptionProductId()
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CCheckInventoryCompensation_003Ed__53))]
	public UniTask CheckInventoryCompensation(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CTryPurchaseProductInternal_003Ed__54))]
	private UniTask<PurchaseResult?> TryPurchaseProductInternal(SKProduct product, IReadOnlyList<IDataModelItem> loot, string? shopItemId, string? offerId, SelectorPaymentServicePopUp? selector, CancellationToken token)
	{
		return default;
	}

	private UniTask<IReadOnlyList<IDataModelItem>> ApplyPurchaseItem(NetworkInventoryItem item, SKProductType productType, CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CApplySubscription_003Ed__56))]
	private UniTask<IReadOnlyList<IDataModelItem>> ApplySubscription(string productId, CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CApplyOffer_003Ed__57))]
	private UniTask<IReadOnlyList<IDataModelItem>> ApplyOffer(string offerId, NetworkInventoryItem item, CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CApplyShopPack_003Ed__58))]
	private UniTask<IReadOnlyList<IDataModelItem>> ApplyShopPack(NetworkInventoryItem item, CancellationToken cancellationToken)
	{
		return default;
	}

	private void InitCultureInfo()
	{
	}

	private IBaseWindow ShowRewardPopup(string productId, string offerId, IReadOnlyList<IDataModelItem> rewards, bool isExternalShop)
	{
		return null;
	}

	public void NonConfirmedPurchaseReceived()
	{
	}

	[AsyncStateMachine(typeof(_003CNonConfirmedPurchaseReceivedAsync_003Ed__63))]
	private UniTask NonConfirmedPurchaseReceivedAsync(CancellationToken token)
	{
		return default;
	}

	private bool TryGetPurchaseProcess(SKPurchasedProduct purchasedProduct, out PurchaseProcess process)
	{
		process = null;
		return false;
	}

	private void SetActiveSubscriptions(SKInAppSubscription[] subscriptions)
	{
	}

	[AsyncStateMachine(typeof(_003CPurchaseComplete_003Ed__66))]
	private UniTask PurchaseComplete(NetworkInventoryItem inventoryItem, CancellationToken cancellationToken)
	{
		return default;
	}

	private void DataEventDayCircleChangedHandler()
	{
	}

	[AsyncStateMachine(typeof(_003CUpdatePaymentStatistics_003Ed__68))]
	private UniTask UpdatePaymentStatistics(CancellationToken token)
	{
		return default;
	}

	private void InitFacebook()
	{
	}

	private void SendFacebookEvent(SKPurchasedProduct purchasedProduct, SKProduct product)
	{
	}
}
