namespace TapjoyUnity.Internal;

[Nullable(0)]
[NullableContext(1)]
public abstract class ApiBinding
{
	[NullableContext(0)]
	public sealed class OnInstanceSetHandler : MulticastDelegate
	{

		public OnInstanceSetHandler(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke() { }

	}

	protected const string DEFAULT_EVENT_VALUE_NAME = "value"; //Field offset: 0x0
	protected const string VERSION_NAME = "14.4.0"; //Field offset: 0x0
	protected const string CONNECT_FLAG_DICTIONARY_NAME = "connectFlags"; //Field offset: 0x0
	private static ApiBinding instance; //Field offset: 0x0
	private static OnInstanceSetHandler onInstanceSetHandler; //Field offset: 0x8
	private string name; //Field offset: 0x10

	public static ApiBinding Instance
	{
		 get { } //Length: 152
	}

	internal string Name
	{
		internal get { } //Length: 8
	}

	internal static OnInstanceSetHandler OnInstanceSet
	{
		internal set { } //Length: 192
	}

	protected ApiBinding(string name) { }

	public abstract void ActionRequestCancelled(string requestId) { }

	public abstract void ActionRequestCompleted(string requestId) { }

	public abstract void ActivateUnitySupport() { }

	public abstract void AddUserTag(string tag) { }

	public abstract void AwardCurrency(int points) { }

	public abstract void ClearUserTags() { }

	public abstract void Connect(string sdkKey, Dictionary<String, Object> flag) { }

	public abstract void CreatePlacement(string placementGuid, string placementName) { }

	public abstract void DestroyOfferwallDiscover() { }

	public abstract void DismissPlacementContent() { }

	public static ApiBinding get_Instance() { }

	internal string get_Name() { }

	public abstract int GetBelowConsentAge() { }

	public abstract int GetCurrencyBalance(string placementGuid, string currencyId) { }

	public abstract void GetCurrencyBalance() { }

	public abstract string GetCustomParameter() { }

	public abstract LoggingLevel GetLoggingLevel() { }

	public abstract int GetMaxLevel() { }

	public abstract bool GetOptOutAdvertisingID() { }

	public abstract void GetPrivacyPolicy() { }

	public abstract int GetRequiredAmount(string placementGuid, string currencyId) { }

	public abstract double GetScreenScale() { }

	public abstract string GetSDKVersion() { }

	public abstract int GetSubjectToGDPR() { }

	public abstract int GetUserConsent() { }

	public abstract string GetUserID() { }

	public abstract int GetUserLevel() { }

	public abstract int GetUserSegment() { }

	public abstract List<String> GetUserTags() { }

	public abstract string GetUSPrivacy() { }

	public abstract bool IsPlacementContentAvailable(string placementGuid) { }

	public abstract bool IsPlacementContentReady(string placementGuid) { }

	public abstract void OptOutAdvertisingID(bool optOut) { }

	public abstract void RemoveActionRequest(string requestId) { }

	public abstract void RemovePlacement(string placementGuid) { }

	public abstract void RemoveUserTag(string tag) { }

	public abstract void RequestOfferwallDiscover(string placementName, float left, float top, float width, float height) { }

	public abstract void RequestOfferwallDiscover(string placementName, float height) { }

	public abstract void RequestPlacementContent(string placementGuid) { }

	internal static void set_OnInstanceSet(OnInstanceSetHandler value) { }

	public abstract void SetBelowConsentAge(TJStatus belowConsentAge) { }

	public abstract void SetCurrencyBalance(string placementGuid, string currencyId, int balance) { }

	public abstract void SetCustomParameter(string customParam) { }

	public abstract void SetEntryPoint(string placementGuid, TJEntryPoint entryPoint) { }

	protected static void SetInstance(ApiBinding value) { }

	public abstract void SetLoggingLevel(LoggingLevel loggingLevel) { }

	public abstract void SetMaxLevel(int maxUserLevel) { }

	public abstract void SetRequiredAmount(string placementGuid, string currencyId, int amount) { }

	public abstract void SetSubjectToGDPR(TJStatus subject) { }

	public abstract void SetUserConsent(TJStatus consent) { }

	public abstract void SetUserID(string userId) { }

	public abstract void SetUserLevel(int userLevel) { }

	public abstract void SetUserSegment(TJSegment userSegment) { }

	public abstract void SetUSPrivacy(string privacyConsent) { }

	public abstract void ShowDefaultEarnedCurrencyAlert() { }

	public abstract void ShowOfferwallDiscover() { }

	public abstract void ShowPlacementContent(string placementGuid) { }

	public abstract void SpendCurrency(int points) { }

	public abstract void TrackPurchase(string currencyCode, double price) { }

}

