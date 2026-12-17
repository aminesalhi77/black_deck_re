namespace TapjoyUnity.Internal;

[Nullable(0)]
[NullableContext(1)]
public sealed class ApiBindingAndroid : ApiBinding
{
	private AndroidJavaClass tapjoyJavaAPI; //Field offset: 0x18
	private AndroidJavaClass tjSupportClass; //Field offset: 0x20
	private bool canPassNullArgument; //Field offset: 0x28

	private ApiBindingAndroid() { }

	public virtual void ActionRequestCancelled(string requestID) { }

	public virtual void ActionRequestCompleted(string requestID) { }

	public virtual void ActivateUnitySupport() { }

	public virtual void AddUserTag(string tag) { }

	public virtual void AwardCurrency(int amount) { }

	private static bool CanPassNullArgument() { }

	public virtual void ClearUserTags() { }

	public virtual void Connect(string sdkKey, Dictionary<String, Object> flags) { }

	public virtual void CreatePlacement(string placementGuid, string placementName) { }

	public virtual void DestroyOfferwallDiscover() { }

	public virtual void DismissPlacementContent() { }

	public virtual int GetBelowConsentAge() { }

	public virtual void GetCurrencyBalance() { }

	public virtual int GetCurrencyBalance(string placementGuid, string currencyId) { }

	public virtual string GetCustomParameter() { }

	public virtual LoggingLevel GetLoggingLevel() { }

	public virtual int GetMaxLevel() { }

	public virtual bool GetOptOutAdvertisingID() { }

	public virtual void GetPrivacyPolicy() { }

	public virtual int GetRequiredAmount(string placementGuid, string currencyId) { }

	public virtual double GetScreenScale() { }

	public virtual string GetSDKVersion() { }

	public virtual int GetSubjectToGDPR() { }

	public virtual int GetUserConsent() { }

	public virtual string GetUserID() { }

	public virtual int GetUserLevel() { }

	public virtual int GetUserSegment() { }

	public virtual List<String> GetUserTags() { }

	public virtual string GetUSPrivacy() { }

	public static void Install() { }

	public virtual bool IsPlacementContentAvailable(string placementGuid) { }

	public virtual bool IsPlacementContentReady(string placementGuid) { }

	private string MakeStringUnitySafe(string s) { }

	public virtual void OptOutAdvertisingID(bool optOut) { }

	public virtual void RemoveActionRequest(string requestID) { }

	public virtual void RemovePlacement(string placementGuid) { }

	public virtual void RemoveUserTag(string tag) { }

	public virtual void RequestOfferwallDiscover(string placementName, float height) { }

	public virtual void RequestOfferwallDiscover(string placementName, float left, float top, float width, float height) { }

	public virtual void RequestPlacementContent(string placementGuid) { }

	public virtual void SetBelowConsentAge(TJStatus belowConsentAge) { }

	public virtual void SetCurrencyBalance(string placementGuid, string currencyId, int balance) { }

	public virtual void SetCustomParameter(string customParam) { }

	public virtual void SetEntryPoint(string placementGuid, TJEntryPoint entryPoint) { }

	public virtual void SetLoggingLevel(LoggingLevel loggingLevel) { }

	public virtual void SetMaxLevel(int maxUserLevel) { }

	public virtual void SetRequiredAmount(string placementGuid, string currencyId, int amount) { }

	public virtual void SetSubjectToGDPR(TJStatus gdprApplicable) { }

	public virtual void SetUserConsent(TJStatus consent) { }

	public virtual void SetUserID(string userId) { }

	public virtual void SetUserLevel(int userLevel) { }

	public virtual void SetUserSegment(TJSegment userSegment) { }

	public virtual void SetUSPrivacy(string privacyConsent) { }

	public virtual void ShowDefaultEarnedCurrencyAlert() { }

	public virtual void ShowOfferwallDiscover() { }

	public virtual void ShowPlacementContent(string placementGuid) { }

	public virtual void SpendCurrency(int amount) { }

	public virtual void TrackPurchase(string currencyCode, double price) { }

	private void transferDictionaryToJavaWithName(Dictionary<String, String> dictionary, string dictionaryName) { }

	private void transferDictionaryToJavaWithName(Dictionary<String, Object> dictionary, string dictionaryName) { }

}

