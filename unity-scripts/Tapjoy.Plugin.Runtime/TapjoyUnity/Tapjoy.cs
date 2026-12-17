using System;
using System.Collections.Generic;

namespace TapjoyUnity;

public class Tapjoy
{
	public delegate void OnConnectSuccessHandler();

	public delegate void OnConnectFailedHandler(int code, string message);

	public delegate void OnConnectWarningHandler(int code, string message);

	public delegate void OnSetUserIDSuccessHandler();

	public delegate void OnSetUserIDFailedHandler(int code, string errorMessage);

	[Obsolete("Deprecated since 13.4.0.")]
	public delegate void OnSetUserIDFailureHandler(string errorMessage);

	public delegate void OnGetCurrencyBalanceResponseHandler(string currencyName, int balance);

	public delegate void OnGetCurrencyBalanceResponseFailureHandler(string errorMessage);

	public delegate void OnSpendCurrencyResponseHandler(string currencyName, int balance);

	public delegate void OnSpendCurrencyResponseFailureHandler(string errorMessage);

	public delegate void OnAwardCurrencyResponseHandler(string currencyName, int balance);

	public delegate void OnAwardCurrencyResponseFailureHandler(string errorMessage);

	public delegate void OnEarnedCurrencyHandler(string currencyName, int amount);

	internal const string VERSION_NAME = "14.4.0";

	internal const string VERSION_SUFFIX = "";

	private static bool _isConnected;

	private static OnConnectSuccessHandler OnConnectSuccessInvoker;

	private static OnConnectSuccessHandler OnConnectSuccessInternalInvoker;

	private static OnConnectFailedHandler OnConnectFailedInvoker;

	private static OnConnectFailedHandler OnConnectFailedInternalInvoker;

	private static OnConnectWarningHandler OnConnectWarningInvoker;

	private static OnConnectWarningHandler OnConnectWarningInternalInvoker;

	private static OnSetUserIDSuccessHandler OnSetUserIDSuccessInvoker;

	private static OnSetUserIDFailedHandler OnSetUserIDFailedInvoker;

	[Obsolete("Deprecated since 13.4.0.")]
	private static OnSetUserIDFailureHandler OnSetUserIDFailureInvoker;

	private static OnGetCurrencyBalanceResponseHandler OnGetCurrencyBalanceResponseInvoker;

	private static OnGetCurrencyBalanceResponseFailureHandler OnGetCurrencyBalanceResponseFailureInvoker;

	private static OnSpendCurrencyResponseHandler OnSpendCurrencyResponseInvoker;

	private static OnSpendCurrencyResponseFailureHandler OnSpendCurrencyResponseFailureInvoker;

	private static OnAwardCurrencyResponseHandler OnAwardCurrencyResponseInvoker;

	private static OnAwardCurrencyResponseFailureHandler OnAwardCurrencyResponseFailureInvoker;

	private static OnEarnedCurrencyHandler OnEarnedCurrencyInvoker;

	public static string Version => null;

	public static bool IsConnected
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public static event OnConnectSuccessHandler OnConnectSuccess
	{
		add
		{
		}
		remove
		{
		}
	}

	internal static event OnConnectSuccessHandler OnConnectSuccessInternal
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event OnConnectFailedHandler OnConnectFailed
	{
		add
		{
		}
		remove
		{
		}
	}

	internal static event OnConnectFailedHandler OnConnectFailedInternal
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event OnConnectWarningHandler OnConnectWarning
	{
		add
		{
		}
		remove
		{
		}
	}

	internal static event OnConnectWarningHandler OnConnectWarningInternal
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event OnSetUserIDSuccessHandler OnSetUserIDSuccess
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event OnSetUserIDFailedHandler OnSetUserIDFailed
	{
		add
		{
		}
		remove
		{
		}
	}

	[Obsolete("Deprecated since 13.4.0.")]
	public static event OnSetUserIDFailureHandler OnSetUserIDFailure
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event OnGetCurrencyBalanceResponseHandler OnGetCurrencyBalanceResponse
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event OnGetCurrencyBalanceResponseFailureHandler OnGetCurrencyBalanceResponseFailure
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event OnSpendCurrencyResponseHandler OnSpendCurrencyResponse
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event OnSpendCurrencyResponseFailureHandler OnSpendCurrencyResponseFailure
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event OnAwardCurrencyResponseHandler OnAwardCurrencyResponse
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event OnAwardCurrencyResponseFailureHandler OnAwardCurrencyResponseFailure
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event OnEarnedCurrencyHandler OnEarnedCurrency
	{
		add
		{
		}
		remove
		{
		}
	}

	public static void Connect()
	{
	}

	public static void Connect(string sdkKey)
	{
	}

	public static void Connect(string sdkKey, Dictionary<string, object> connectFlags)
	{
	}

	public static void SetLoggingLevel(LoggingLevel loggingLevel)
	{
	}

	public static LoggingLevel GetLoggingLevel()
	{
		return LoggingLevel.Error;
	}

	[Obsolete("Deprecated since 14.4.0.")]
	public static void SetDebugEnabled(bool enable)
	{
	}

	public static void OptOutAdvertisingID(bool optOut)
	{
	}

	public static bool GetOptOutAdvertisingID()
	{
		return false;
	}

	[Obsolete("Deprecated since 14.1.0.")]
	public static void ActionComplete(string actionID)
	{
	}

	public static void SetUserID(string userId)
	{
	}

	public static string GetUserID()
	{
		return null;
	}

	public static void SetCustomParameter(string customParam)
	{
	}

	public static string GetCustomParameter()
	{
		return null;
	}

	public static void SetUserLevel(int userLevel)
	{
	}

	public static int GetUserLevel()
	{
		return 0;
	}

	public static void SetMaxLevel(int maxUserLevel)
	{
	}

	public static int GetMaxLevel()
	{
		return 0;
	}

	public static void SetUserSegment(TJSegment userSegment)
	{
	}

	public static TJSegment GetUserSegment()
	{
		return TJSegment.NonPayer;
	}

	public static double GetScreenScale()
	{
		return 0.0;
	}

	public static void ClearUserTags()
	{
	}

	public static List<string> GetUserTags()
	{
		return null;
	}

	public static void AddUserTag(string tag)
	{
	}

	public static void RemoveUserTag(string tag)
	{
	}

	public static void TrackPurchase(string currencyCode, double productPrice)
	{
	}

	public static void TrackPurchase(string productId, string currencyCode, double productPrice, string campaignId = null)
	{
	}

	public static void TrackPurchaseInGooglePlayStore(string skuDetails, string purchaseData, string dataSignature, string campaignId = null)
	{
	}

	public static void TrackPurchaseInAppleAppStore(string productId, string currencyCode, double productPrice, string transactionId, string campaignId = null)
	{
	}

	public static void AwardCurrency(int amount)
	{
	}

	public static void GetCurrencyBalance()
	{
	}

	public static void SpendCurrency(int amount)
	{
	}

	[Obsolete("Deprecated since 14.2.0.")]
	public static string GetSupportURL()
	{
		return null;
	}

	[Obsolete("Deprecated since 14.2.0.")]
	public static string GetSupportURL(string currencyID)
	{
		return null;
	}

	public static void ShowDefaultEarnedCurrencyAlert()
	{
	}

	internal static void DispatchConnectEvent(string connectCallbackMethod)
	{
	}

	internal static void DispatchSetUserIDEvent(string commaDelimitedMessage)
	{
	}

	internal static void DispatchCurrencyEvent(string commaDelimitedMessage)
	{
	}
}
