namespace TapjoyUnity.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class ApiBindingNone : ApiBinding
{

	public ApiBindingNone() { }

	public virtual void ActionRequestCancelled(string requestId) { }

	public virtual void ActionRequestCompleted(string requestId) { }

	public virtual void ActivateUnitySupport() { }

	public virtual void AddUserTag(string tag) { }

	public virtual void AwardCurrency(int amount) { }

	public virtual void ClearUserTags() { }

	public virtual void Connect(string sdkKey, Dictionary<String, Object> flag) { }

	public virtual void CreatePlacement(string placementGuid, string eventName) { }

	public virtual void DestroyOfferwallDiscover() { }

	public virtual void DismissPlacementContent() { }

	public virtual int GetBelowConsentAge() { }

	public virtual int GetCurrencyBalance(string placementGuid, string currencyId) { }

	public virtual void GetCurrencyBalance() { }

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

	public virtual bool IsPlacementContentAvailable(string placementGuid) { }

	public virtual bool IsPlacementContentReady(string placementGuid) { }

	public virtual void OptOutAdvertisingID(bool optOut) { }

	public virtual void RemoveActionRequest(string requestID) { }

	public virtual void RemovePlacement(string placementGuid) { }

	public virtual void RemoveUserTag(string tag) { }

	public virtual void RequestOfferwallDiscover(string placementName, float height) { }

	public virtual void RequestOfferwallDiscover(string placementName, float left, float top, float width, float height) { }

	public virtual void RequestPlacementContent(string placementGuid) { }

	public virtual void SetBelowConsentAge(TJStatus isBelowConsentAge) { }

	public virtual void SetCurrencyBalance(string placementGuid, string currencyId, int balance) { }

	public virtual void SetCustomParameter(string customParam) { }

	public virtual void SetEntryPoint(string placementGuid, TJEntryPoint entryPoint) { }

	public virtual void SetLoggingLevel(LoggingLevel loggingLevel) { }

	public virtual void SetMaxLevel(int maxUserLevel) { }

	public virtual void SetRequiredAmount(string placementGuid, string currencyId, int amount) { }

	public virtual void SetSubjectToGDPR(TJStatus subject) { }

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

}

