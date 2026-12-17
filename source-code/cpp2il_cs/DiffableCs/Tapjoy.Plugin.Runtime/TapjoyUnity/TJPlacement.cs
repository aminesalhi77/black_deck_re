namespace TapjoyUnity;

[Nullable(0)]
[NullableContext(1)]
public class TJPlacement
{
	[NullableContext(0)]
	[Obsolete("Deprecated since 14.2.0.")]
	internal sealed class OnClickHandler : MulticastDelegate
	{

		public OnClickHandler(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(TJPlacement placement, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		[NullableContext(1)]
		public override void Invoke(TJPlacement placement) { }

	}

	[NullableContext(0)]
	internal sealed class OnContentDismissHandler : MulticastDelegate
	{

		public OnContentDismissHandler(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(TJPlacement placement, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		[NullableContext(1)]
		public override void Invoke(TJPlacement placement) { }

	}

	[NullableContext(0)]
	internal sealed class OnContentReadyHandler : MulticastDelegate
	{

		public OnContentReadyHandler(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(TJPlacement placement, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		[NullableContext(1)]
		public override void Invoke(TJPlacement placement) { }

	}

	[NullableContext(0)]
	internal sealed class OnContentShowHandler : MulticastDelegate
	{

		public OnContentShowHandler(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(TJPlacement placement, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		[NullableContext(1)]
		public override void Invoke(TJPlacement placement) { }

	}

	[NullableContext(0)]
	internal sealed class OnPurchaseRequestHandler : MulticastDelegate
	{

		public OnPurchaseRequestHandler(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(TJPlacement placement, TJActionRequest request, string productId, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		[NullableContext(1)]
		public override void Invoke(TJPlacement placement, TJActionRequest request, string productId) { }

	}

	[NullableContext(0)]
	internal sealed class OnRequestFailureHandler : MulticastDelegate
	{

		public OnRequestFailureHandler(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(TJPlacement placement, string error, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		[NullableContext(1)]
		public override void Invoke(TJPlacement placement, string error) { }

	}

	[NullableContext(0)]
	internal sealed class OnRequestSuccessHandler : MulticastDelegate
	{

		public OnRequestSuccessHandler(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(TJPlacement placement, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		[NullableContext(1)]
		public override void Invoke(TJPlacement placement) { }

	}

	[NullableContext(0)]
	internal sealed class OnRewardRequestHandler : MulticastDelegate
	{

		public OnRewardRequestHandler(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(TJPlacement placement, TJActionRequest request, string itemId, int quantity, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		[NullableContext(1)]
		public override void Invoke(TJPlacement placement, TJActionRequest request, string itemId, int quantity) { }

	}

	[NullableContext(0)]
	internal sealed class OnSetCurrencyAmountRequiredFailureHandler : MulticastDelegate
	{

		public OnSetCurrencyAmountRequiredFailureHandler(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(TJPlacement placement, int code, string error, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		[NullableContext(1)]
		public override void Invoke(TJPlacement placement, int code, string error) { }

	}

	[NullableContext(0)]
	internal sealed class OnSetCurrencyAmountRequiredSuccessHandler : MulticastDelegate
	{

		public OnSetCurrencyAmountRequiredSuccessHandler(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(TJPlacement placement, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		[NullableContext(1)]
		public override void Invoke(TJPlacement placement) { }

	}

	[NullableContext(0)]
	internal sealed class OnSetCurrencyBalanceFailureHandler : MulticastDelegate
	{

		public OnSetCurrencyBalanceFailureHandler(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(TJPlacement placement, int code, string error, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		[NullableContext(1)]
		public override void Invoke(TJPlacement placement, int code, string error) { }

	}

	[NullableContext(0)]
	internal sealed class OnSetCurrencyBalanceSuccessHandler : MulticastDelegate
	{

		public OnSetCurrencyBalanceSuccessHandler(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(TJPlacement placement, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		[NullableContext(1)]
		public override void Invoke(TJPlacement placement) { }

	}

	private static Dictionary<String, WeakReference> placementDictionary; //Field offset: 0x0
	internal static TapjoyAction<String> OnShowContentCalled; //Field offset: 0x8
	private static OnRequestSuccessHandler OnRequestSuccessInvoker; //Field offset: 0x10
	private static OnRequestFailureHandler OnRequestFailureInvoker; //Field offset: 0x18
	private static OnContentReadyHandler OnContentReadyInvoker; //Field offset: 0x20
	private static OnContentShowHandler OnContentShowInvoker; //Field offset: 0x28
	private static OnContentDismissHandler OnContentDismissInvoker; //Field offset: 0x30
	[Obsolete("Deprecated since 14.2.0.")]
	private static OnClickHandler OnClickInvoker; //Field offset: 0x38
	private static OnPurchaseRequestHandler OnPurchaseRequestInvoker; //Field offset: 0x40
	private static OnRewardRequestHandler OnRewardRequestInvoker; //Field offset: 0x48
	private static OnSetCurrencyBalanceSuccessHandler OnSetCurrencyBalanceSuccessInvoker; //Field offset: 0x50
	private static OnSetCurrencyBalanceFailureHandler OnSetCurrencyBalanceFailureInvoker; //Field offset: 0x58
	private static OnSetCurrencyAmountRequiredSuccessHandler OnSetCurrencyAmountRequiredSuccessInvoker; //Field offset: 0x60
	private static OnSetCurrencyAmountRequiredFailureHandler OnSetCurrencyAmountRequiredFailureInvoker; //Field offset: 0x68
	private string _placementName; //Field offset: 0x10
	private string _guid; //Field offset: 0x18

	[Obsolete("Deprecated since 14.2.0.")]
	public static event OnClickHandler OnClick
	{
		 add { } //Length: 196
		 remove { } //Length: 196
	}

	public static event OnContentDismissHandler OnContentDismiss
	{
		 add { } //Length: 196
		 remove { } //Length: 196
	}

	public static event OnContentReadyHandler OnContentReady
	{
		 add { } //Length: 196
		 remove { } //Length: 196
	}

	public static event OnContentShowHandler OnContentShow
	{
		 add { } //Length: 196
		 remove { } //Length: 196
	}

	public static event OnPurchaseRequestHandler OnPurchaseRequest
	{
		 add { } //Length: 196
		 remove { } //Length: 196
	}

	public static event OnRequestFailureHandler OnRequestFailure
	{
		 add { } //Length: 196
		 remove { } //Length: 196
	}

	public static event OnRequestSuccessHandler OnRequestSuccess
	{
		 add { } //Length: 196
		 remove { } //Length: 196
	}

	public static event OnRewardRequestHandler OnRewardRequest
	{
		 add { } //Length: 196
		 remove { } //Length: 196
	}

	public static event OnSetCurrencyAmountRequiredFailureHandler OnSetCurrencyAmountRequiredFailure
	{
		 add { } //Length: 196
		 remove { } //Length: 196
	}

	public static event OnSetCurrencyAmountRequiredSuccessHandler OnSetCurrencyAmountRequiredSuccess
	{
		 add { } //Length: 196
		 remove { } //Length: 196
	}

	public static event OnSetCurrencyBalanceFailureHandler OnSetCurrencyBalanceFailure
	{
		 add { } //Length: 196
		 remove { } //Length: 196
	}

	public static event OnSetCurrencyBalanceSuccessHandler OnSetCurrencyBalanceSuccess
	{
		 add { } //Length: 196
		 remove { } //Length: 196
	}

	private static TJPlacement() { }

	private TJPlacement(string placementName) { }

	public static void add_OnClick(OnClickHandler value) { }

	public static void add_OnContentDismiss(OnContentDismissHandler value) { }

	public static void add_OnContentReady(OnContentReadyHandler value) { }

	public static void add_OnContentShow(OnContentShowHandler value) { }

	public static void add_OnPurchaseRequest(OnPurchaseRequestHandler value) { }

	public static void add_OnRequestFailure(OnRequestFailureHandler value) { }

	public static void add_OnRequestSuccess(OnRequestSuccessHandler value) { }

	public static void add_OnRewardRequest(OnRewardRequestHandler value) { }

	public static void add_OnSetCurrencyAmountRequiredFailure(OnSetCurrencyAmountRequiredFailureHandler value) { }

	public static void add_OnSetCurrencyAmountRequiredSuccess(OnSetCurrencyAmountRequiredSuccessHandler value) { }

	public static void add_OnSetCurrencyBalanceFailure(OnSetCurrencyBalanceFailureHandler value) { }

	public static void add_OnSetCurrencyBalanceSuccess(OnSetCurrencyBalanceSuccessHandler value) { }

	public static TJPlacement CreatePlacement(string placementName) { }

	public static void DismissContent() { }

	internal static void DispatchPlacementEvent(string commaDelimitedMessage) { }

	protected virtual void Finalize() { }

	public int GetCurrencyBalance(string currencyId) { }

	public string GetName() { }

	public int GetRequiredAmount(string currencyId) { }

	public bool IsContentAvailable() { }

	public bool IsContentReady() { }

	public static void remove_OnClick(OnClickHandler value) { }

	public static void remove_OnContentDismiss(OnContentDismissHandler value) { }

	public static void remove_OnContentReady(OnContentReadyHandler value) { }

	public static void remove_OnContentShow(OnContentShowHandler value) { }

	public static void remove_OnPurchaseRequest(OnPurchaseRequestHandler value) { }

	public static void remove_OnRequestFailure(OnRequestFailureHandler value) { }

	public static void remove_OnRequestSuccess(OnRequestSuccessHandler value) { }

	public static void remove_OnRewardRequest(OnRewardRequestHandler value) { }

	public static void remove_OnSetCurrencyAmountRequiredFailure(OnSetCurrencyAmountRequiredFailureHandler value) { }

	public static void remove_OnSetCurrencyAmountRequiredSuccess(OnSetCurrencyAmountRequiredSuccessHandler value) { }

	public static void remove_OnSetCurrencyBalanceFailure(OnSetCurrencyBalanceFailureHandler value) { }

	public static void remove_OnSetCurrencyBalanceSuccess(OnSetCurrencyBalanceSuccessHandler value) { }

	public void RequestContent() { }

	public void SetCurrencyBalance(string currencyId, int balance) { }

	public void SetEntryPoint(TJEntryPoint entryPoint) { }

	public void SetRequiredAmount(string currencyId, int amount) { }

	public void ShowContent() { }

}

