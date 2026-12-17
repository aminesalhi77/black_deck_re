using System.Collections.Generic;
using UnityEngine;

namespace TapjoyUnity.Internal;

public sealed class ApiBindingAndroid : ApiBinding
{
	private AndroidJavaClass tapjoyJavaAPI;

	private AndroidJavaClass tjSupportClass;

	private bool canPassNullArgument;

	public static void Install()
	{
	}

	private ApiBindingAndroid()
		: base(null)
	{
	}

	private static bool CanPassNullArgument()
	{
		return false;
	}

	public override void Connect(string sdkKey, Dictionary<string, object> flags)
	{
	}

	private void transferDictionaryToJavaWithName(Dictionary<string, object> dictionary, string dictionaryName)
	{
	}

	private void transferDictionaryToJavaWithName(Dictionary<string, string> dictionary, string dictionaryName)
	{
	}

	public override string GetSDKVersion()
	{
		return null;
	}

	public override void SetLoggingLevel(LoggingLevel loggingLevel)
	{
	}

	public override LoggingLevel GetLoggingLevel()
	{
		return LoggingLevel.Error;
	}

	public override void GetPrivacyPolicy()
	{
	}

	public override void SetSubjectToGDPR(TJStatus gdprApplicable)
	{
	}

	public override int GetSubjectToGDPR()
	{
		return 0;
	}

	public override void SetUserConsent(TJStatus consent)
	{
	}

	public override int GetUserConsent()
	{
		return 0;
	}

	public override void SetBelowConsentAge(TJStatus belowConsentAge)
	{
	}

	public override int GetBelowConsentAge()
	{
		return 0;
	}

	public override void SetUSPrivacy(string privacyConsent)
	{
	}

	public override string GetUSPrivacy()
	{
		return null;
	}

	public override void OptOutAdvertisingID(bool optOut)
	{
	}

	public override bool GetOptOutAdvertisingID()
	{
		return false;
	}

	public override void ActivateUnitySupport()
	{
	}

	public override void AwardCurrency(int amount)
	{
	}

	public override void GetCurrencyBalance()
	{
	}

	public override void SpendCurrency(int amount)
	{
	}

	public override void ShowDefaultEarnedCurrencyAlert()
	{
	}

	public override void CreatePlacement(string placementGuid, string placementName)
	{
	}

	public override void DismissPlacementContent()
	{
	}

	public override void RequestPlacementContent(string placementGuid)
	{
	}

	public override void ShowPlacementContent(string placementGuid)
	{
	}

	public override bool IsPlacementContentReady(string placementGuid)
	{
		return false;
	}

	public override bool IsPlacementContentAvailable(string placementGuid)
	{
		return false;
	}

	public override void SetCurrencyBalance(string placementGuid, string currencyId, int balance)
	{
	}

	public override int GetCurrencyBalance(string placementGuid, string currencyId)
	{
		return 0;
	}

	public override void SetRequiredAmount(string placementGuid, string currencyId, int amount)
	{
	}

	public override int GetRequiredAmount(string placementGuid, string currencyId)
	{
		return 0;
	}

	public override void ActionRequestCompleted(string requestID)
	{
	}

	public override void ActionRequestCancelled(string requestID)
	{
	}

	public override void RemovePlacement(string placementGuid)
	{
	}

	public override void RequestOfferwallDiscover(string placementName, float height)
	{
	}

	public override void RequestOfferwallDiscover(string placementName, float left, float top, float width, float height)
	{
	}

	public override void ShowOfferwallDiscover()
	{
	}

	public override void DestroyOfferwallDiscover()
	{
	}

	public override void RemoveActionRequest(string requestID)
	{
	}

	public override void SetEntryPoint(string placementGuid, TJEntryPoint entryPoint)
	{
	}

	public override void SetUserID(string userId)
	{
	}

	public override string GetUserID()
	{
		return null;
	}

	public override void SetCustomParameter(string customParam)
	{
	}

	public override string GetCustomParameter()
	{
		return null;
	}

	public override void SetUserLevel(int userLevel)
	{
	}

	public override int GetUserLevel()
	{
		return 0;
	}

	public override void SetMaxLevel(int maxUserLevel)
	{
	}

	public override int GetMaxLevel()
	{
		return 0;
	}

	public override void SetUserSegment(TJSegment userSegment)
	{
	}

	public override int GetUserSegment()
	{
		return 0;
	}

	public override double GetScreenScale()
	{
		return 0.0;
	}

	public override void ClearUserTags()
	{
	}

	public override List<string> GetUserTags()
	{
		return null;
	}

	public override void AddUserTag(string tag)
	{
	}

	public override void RemoveUserTag(string tag)
	{
	}

	public override void TrackPurchase(string currencyCode, double price)
	{
	}

	private string MakeStringUnitySafe(string s)
	{
		return null;
	}
}
