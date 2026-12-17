namespace TapjoyUnity;

[Nullable(0)]
[NullableContext(1)]
public class Tapjoy
{
	[NullableContext(0)]
	internal sealed class OnAwardCurrencyResponseFailureHandler : MulticastDelegate
	{

		public OnAwardCurrencyResponseFailureHandler(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(string errorMessage, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		[NullableContext(1)]
		public override void Invoke(string errorMessage) { }

	}

	[NullableContext(0)]
	internal sealed class OnAwardCurrencyResponseHandler : MulticastDelegate
	{

		public OnAwardCurrencyResponseHandler(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(string currencyName, int balance, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		[NullableContext(1)]
		public override void Invoke(string currencyName, int balance) { }

	}

	[NullableContext(0)]
	internal sealed class OnConnectFailedHandler : MulticastDelegate
	{

		public OnConnectFailedHandler(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(int code, string message, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		[NullableContext(1)]
		public override void Invoke(int code, string message) { }

	}

	[NullableContext(0)]
	internal sealed class OnConnectSuccessHandler : MulticastDelegate
	{

		public OnConnectSuccessHandler(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke() { }

	}

	[NullableContext(0)]
	internal sealed class OnConnectWarningHandler : MulticastDelegate
	{

		public OnConnectWarningHandler(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(int code, string message, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		[NullableContext(1)]
		public override void Invoke(int code, string message) { }

	}

	[NullableContext(0)]
	internal sealed class OnEarnedCurrencyHandler : MulticastDelegate
	{

		public OnEarnedCurrencyHandler(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(string currencyName, int amount, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		[NullableContext(1)]
		public override void Invoke(string currencyName, int amount) { }

	}

	[NullableContext(0)]
	internal sealed class OnGetCurrencyBalanceResponseFailureHandler : MulticastDelegate
	{

		public OnGetCurrencyBalanceResponseFailureHandler(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(string errorMessage, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		[NullableContext(1)]
		public override void Invoke(string errorMessage) { }

	}

	[NullableContext(0)]
	internal sealed class OnGetCurrencyBalanceResponseHandler : MulticastDelegate
	{

		public OnGetCurrencyBalanceResponseHandler(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(string currencyName, int balance, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		[NullableContext(1)]
		public override void Invoke(string currencyName, int balance) { }

	}

	[NullableContext(0)]
	internal sealed class OnSetUserIDFailedHandler : MulticastDelegate
	{

		public OnSetUserIDFailedHandler(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(int code, string errorMessage, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		[NullableContext(1)]
		public override void Invoke(int code, string errorMessage) { }

	}

	[NullableContext(0)]
	[Obsolete("Deprecated since 13.4.0.")]
	internal sealed class OnSetUserIDFailureHandler : MulticastDelegate
	{

		public OnSetUserIDFailureHandler(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(string errorMessage, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		[NullableContext(1)]
		public override void Invoke(string errorMessage) { }

	}

	[NullableContext(0)]
	internal sealed class OnSetUserIDSuccessHandler : MulticastDelegate
	{

		public OnSetUserIDSuccessHandler(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke() { }

	}

	[NullableContext(0)]
	internal sealed class OnSpendCurrencyResponseFailureHandler : MulticastDelegate
	{

		public OnSpendCurrencyResponseFailureHandler(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(string errorMessage, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		[NullableContext(1)]
		public override void Invoke(string errorMessage) { }

	}

	[NullableContext(0)]
	internal sealed class OnSpendCurrencyResponseHandler : MulticastDelegate
	{

		public OnSpendCurrencyResponseHandler(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(string currencyName, int balance, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		[NullableContext(1)]
		public override void Invoke(string currencyName, int balance) { }

	}

	internal const string VERSION_NAME = "14.4.0"; //Field offset: 0x0
	internal const string VERSION_SUFFIX = ""; //Field offset: 0x0
	private static bool _isConnected; //Field offset: 0x0
	private static OnConnectSuccessHandler OnConnectSuccessInvoker; //Field offset: 0x8
	private static OnConnectSuccessHandler OnConnectSuccessInternalInvoker; //Field offset: 0x10
	private static OnConnectFailedHandler OnConnectFailedInvoker; //Field offset: 0x18
	private static OnConnectFailedHandler OnConnectFailedInternalInvoker; //Field offset: 0x20
	private static OnConnectWarningHandler OnConnectWarningInvoker; //Field offset: 0x28
	private static OnConnectWarningHandler OnConnectWarningInternalInvoker; //Field offset: 0x30
	private static OnSetUserIDSuccessHandler OnSetUserIDSuccessInvoker; //Field offset: 0x38
	private static OnSetUserIDFailedHandler OnSetUserIDFailedInvoker; //Field offset: 0x40
	[Obsolete("Deprecated since 13.4.0.")]
	private static OnSetUserIDFailureHandler OnSetUserIDFailureInvoker; //Field offset: 0x48
	private static OnGetCurrencyBalanceResponseHandler OnGetCurrencyBalanceResponseInvoker; //Field offset: 0x50
	private static OnGetCurrencyBalanceResponseFailureHandler OnGetCurrencyBalanceResponseFailureInvoker; //Field offset: 0x58
	private static OnSpendCurrencyResponseHandler OnSpendCurrencyResponseInvoker; //Field offset: 0x60
	private static OnSpendCurrencyResponseFailureHandler OnSpendCurrencyResponseFailureInvoker; //Field offset: 0x68
	private static OnAwardCurrencyResponseHandler OnAwardCurrencyResponseInvoker; //Field offset: 0x70
	private static OnAwardCurrencyResponseFailureHandler OnAwardCurrencyResponseFailureInvoker; //Field offset: 0x78
	private static OnEarnedCurrencyHandler OnEarnedCurrencyInvoker; //Field offset: 0x80

	public static event OnAwardCurrencyResponseHandler OnAwardCurrencyResponse
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public static event OnAwardCurrencyResponseFailureHandler OnAwardCurrencyResponseFailure
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public static event OnConnectFailedHandler OnConnectFailed
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	internal static event OnConnectFailedHandler OnConnectFailedInternal
	{
		internal add { } //Length: 180
		internal remove { } //Length: 180
	}

	public static event OnConnectSuccessHandler OnConnectSuccess
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	internal static event OnConnectSuccessHandler OnConnectSuccessInternal
	{
		internal add { } //Length: 180
		internal remove { } //Length: 180
	}

	public static event OnConnectWarningHandler OnConnectWarning
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	internal static event OnConnectWarningHandler OnConnectWarningInternal
	{
		internal add { } //Length: 180
		internal remove { } //Length: 180
	}

	public static event OnEarnedCurrencyHandler OnEarnedCurrency
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public static event OnGetCurrencyBalanceResponseHandler OnGetCurrencyBalanceResponse
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public static event OnGetCurrencyBalanceResponseFailureHandler OnGetCurrencyBalanceResponseFailure
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public static event OnSetUserIDFailedHandler OnSetUserIDFailed
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	[Obsolete("Deprecated since 13.4.0.")]
	public static event OnSetUserIDFailureHandler OnSetUserIDFailure
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public static event OnSetUserIDSuccessHandler OnSetUserIDSuccess
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public static event OnSpendCurrencyResponseHandler OnSpendCurrencyResponse
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public static event OnSpendCurrencyResponseFailureHandler OnSpendCurrencyResponseFailure
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public static bool IsConnected
	{
		 get { } //Length: 72
		 set { } //Length: 80
	}

	public static string Version
	{
		 get { } //Length: 148
	}

	public Tapjoy() { }

	[Obsolete("Deprecated since 14.1.0.")]
	public static void ActionComplete(string actionID) { }

	public static void add_OnAwardCurrencyResponse(OnAwardCurrencyResponseHandler value) { }

	public static void add_OnAwardCurrencyResponseFailure(OnAwardCurrencyResponseFailureHandler value) { }

	public static void add_OnConnectFailed(OnConnectFailedHandler value) { }

	internal static void add_OnConnectFailedInternal(OnConnectFailedHandler value) { }

	public static void add_OnConnectSuccess(OnConnectSuccessHandler value) { }

	internal static void add_OnConnectSuccessInternal(OnConnectSuccessHandler value) { }

	public static void add_OnConnectWarning(OnConnectWarningHandler value) { }

	internal static void add_OnConnectWarningInternal(OnConnectWarningHandler value) { }

	public static void add_OnEarnedCurrency(OnEarnedCurrencyHandler value) { }

	public static void add_OnGetCurrencyBalanceResponse(OnGetCurrencyBalanceResponseHandler value) { }

	public static void add_OnGetCurrencyBalanceResponseFailure(OnGetCurrencyBalanceResponseFailureHandler value) { }

	public static void add_OnSetUserIDFailed(OnSetUserIDFailedHandler value) { }

	public static void add_OnSetUserIDFailure(OnSetUserIDFailureHandler value) { }

	public static void add_OnSetUserIDSuccess(OnSetUserIDSuccessHandler value) { }

	public static void add_OnSpendCurrencyResponse(OnSpendCurrencyResponseHandler value) { }

	public static void add_OnSpendCurrencyResponseFailure(OnSpendCurrencyResponseFailureHandler value) { }

	public static void AddUserTag(string tag) { }

	public static void AwardCurrency(int amount) { }

	public static void ClearUserTags() { }

	public static void Connect(string sdkKey, Dictionary<String, Object> connectFlags) { }

	public static void Connect(string sdkKey) { }

	public static void Connect() { }

	internal static void DispatchConnectEvent(string connectCallbackMethod) { }

	internal static void DispatchCurrencyEvent(string commaDelimitedMessage) { }

	internal static void DispatchSetUserIDEvent(string commaDelimitedMessage) { }

	public static bool get_IsConnected() { }

	public static string get_Version() { }

	public static void GetCurrencyBalance() { }

	public static string GetCustomParameter() { }

	public static LoggingLevel GetLoggingLevel() { }

	public static int GetMaxLevel() { }

	public static bool GetOptOutAdvertisingID() { }

	public static double GetScreenScale() { }

	[Obsolete("Deprecated since 14.2.0.")]
	public static string GetSupportURL() { }

	[Obsolete("Deprecated since 14.2.0.")]
	public static string GetSupportURL(string currencyID) { }

	public static string GetUserID() { }

	public static int GetUserLevel() { }

	public static TJSegment GetUserSegment() { }

	public static List<String> GetUserTags() { }

	public static void OptOutAdvertisingID(bool optOut) { }

	public static void remove_OnAwardCurrencyResponse(OnAwardCurrencyResponseHandler value) { }

	public static void remove_OnAwardCurrencyResponseFailure(OnAwardCurrencyResponseFailureHandler value) { }

	public static void remove_OnConnectFailed(OnConnectFailedHandler value) { }

	internal static void remove_OnConnectFailedInternal(OnConnectFailedHandler value) { }

	public static void remove_OnConnectSuccess(OnConnectSuccessHandler value) { }

	internal static void remove_OnConnectSuccessInternal(OnConnectSuccessHandler value) { }

	public static void remove_OnConnectWarning(OnConnectWarningHandler value) { }

	internal static void remove_OnConnectWarningInternal(OnConnectWarningHandler value) { }

	public static void remove_OnEarnedCurrency(OnEarnedCurrencyHandler value) { }

	public static void remove_OnGetCurrencyBalanceResponse(OnGetCurrencyBalanceResponseHandler value) { }

	public static void remove_OnGetCurrencyBalanceResponseFailure(OnGetCurrencyBalanceResponseFailureHandler value) { }

	public static void remove_OnSetUserIDFailed(OnSetUserIDFailedHandler value) { }

	public static void remove_OnSetUserIDFailure(OnSetUserIDFailureHandler value) { }

	public static void remove_OnSetUserIDSuccess(OnSetUserIDSuccessHandler value) { }

	public static void remove_OnSpendCurrencyResponse(OnSpendCurrencyResponseHandler value) { }

	public static void remove_OnSpendCurrencyResponseFailure(OnSpendCurrencyResponseFailureHandler value) { }

	public static void RemoveUserTag(string tag) { }

	public static void set_IsConnected(bool value) { }

	public static void SetCustomParameter(string customParam) { }

	[Obsolete("Deprecated since 14.4.0.")]
	public static void SetDebugEnabled(bool enable) { }

	public static void SetLoggingLevel(LoggingLevel loggingLevel) { }

	public static void SetMaxLevel(int maxUserLevel) { }

	public static void SetUserID(string userId) { }

	public static void SetUserLevel(int userLevel) { }

	public static void SetUserSegment(TJSegment userSegment) { }

	public static void ShowDefaultEarnedCurrencyAlert() { }

	public static void SpendCurrency(int amount) { }

	public static void TrackPurchase(string currencyCode, double productPrice) { }

	public static void TrackPurchase(string productId, string currencyCode, double productPrice, string campaignId = null) { }

	public static void TrackPurchaseInAppleAppStore(string productId, string currencyCode, double productPrice, string transactionId, string campaignId = null) { }

	public static void TrackPurchaseInGooglePlayStore(string skuDetails, string purchaseData, string dataSignature, string campaignId = null) { }

}

