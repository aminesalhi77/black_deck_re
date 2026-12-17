using System.Collections.Generic;

namespace TapjoyUnity.Internal;

public abstract class ApiBinding
{
	internal delegate void OnInstanceSetHandler();

	protected const string DEFAULT_EVENT_VALUE_NAME = "value";

	protected const string VERSION_NAME = "14.4.0";

	protected const string CONNECT_FLAG_DICTIONARY_NAME = "connectFlags";

	private static ApiBinding instance;

	private static OnInstanceSetHandler onInstanceSetHandler;

	private string name;

	public static ApiBinding Instance => null;

	internal static OnInstanceSetHandler OnInstanceSet
	{
		set
		{
		}
	}

	internal string Name => null;

	protected static void SetInstance(ApiBinding value)
	{
	}

	protected ApiBinding(string name)
	{
	}

	public abstract void Connect(string sdkKey, Dictionary<string, object> flag);

	public abstract string GetSDKVersion();

	public abstract void SetLoggingLevel(LoggingLevel loggingLevel);

	public abstract LoggingLevel GetLoggingLevel();

	public abstract void ActivateUnitySupport();

	public abstract void GetPrivacyPolicy();

	public abstract void SetSubjectToGDPR(TJStatus subject);

	public abstract int GetSubjectToGDPR();

	public abstract void SetUserConsent(TJStatus consent);

	public abstract int GetUserConsent();

	public abstract void SetBelowConsentAge(TJStatus belowConsentAge);

	public abstract int GetBelowConsentAge();

	public abstract void SetUSPrivacy(string privacyConsent);

	public abstract string GetUSPrivacy();

	public abstract void OptOutAdvertisingID(bool optOut);

	public abstract bool GetOptOutAdvertisingID();

	public abstract void GetCurrencyBalance();

	public abstract void SpendCurrency(int points);

	public abstract void AwardCurrency(int points);

	public abstract void ShowDefaultEarnedCurrencyAlert();

	public abstract void CreatePlacement(string placementGuid, string placementName);

	public abstract void DismissPlacementContent();

	public abstract void RequestPlacementContent(string placementGuid);

	public abstract void ShowPlacementContent(string placementGuid);

	public abstract void ActionRequestCompleted(string requestId);

	public abstract void ActionRequestCancelled(string requestId);

	public abstract bool IsPlacementContentReady(string placementGuid);

	public abstract bool IsPlacementContentAvailable(string placementGuid);

	public abstract void RemovePlacement(string placementGuid);

	public abstract void SetEntryPoint(string placementGuid, TJEntryPoint entryPoint);

	public abstract void SetCurrencyBalance(string placementGuid, string currencyId, int balance);

	public abstract int GetCurrencyBalance(string placementGuid, string currencyId);

	public abstract void SetRequiredAmount(string placementGuid, string currencyId, int amount);

	public abstract int GetRequiredAmount(string placementGuid, string currencyId);

	public abstract void RequestOfferwallDiscover(string placementName, float height);

	public abstract void RequestOfferwallDiscover(string placementName, float left, float top, float width, float height);

	public abstract void ShowOfferwallDiscover();

	public abstract void DestroyOfferwallDiscover();

	public abstract void RemoveActionRequest(string requestId);

	public abstract void SetUserID(string userId);

	public abstract string GetUserID();

	public abstract void SetCustomParameter(string customParam);

	public abstract string GetCustomParameter();

	public abstract void SetUserLevel(int userLevel);

	public abstract int GetUserLevel();

	public abstract void SetMaxLevel(int maxUserLevel);

	public abstract int GetMaxLevel();

	public abstract void SetUserSegment(TJSegment userSegment);

	public abstract int GetUserSegment();

	public abstract double GetScreenScale();

	public abstract void ClearUserTags();

	public abstract List<string> GetUserTags();

	public abstract void AddUserTag(string tag);

	public abstract void RemoveUserTag(string tag);

	public abstract void TrackPurchase(string currencyCode, double price);
}
