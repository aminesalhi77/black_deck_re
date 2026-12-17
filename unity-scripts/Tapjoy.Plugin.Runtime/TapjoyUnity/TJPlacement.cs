using System;
using System.Collections.Generic;

namespace TapjoyUnity;

public class TJPlacement
{
	public delegate void OnRequestSuccessHandler(TJPlacement placement);

	public delegate void OnRequestFailureHandler(TJPlacement placement, string error);

	public delegate void OnContentReadyHandler(TJPlacement placement);

	public delegate void OnContentShowHandler(TJPlacement placement);

	public delegate void OnContentDismissHandler(TJPlacement placement);

	[Obsolete("Deprecated since 14.2.0.")]
	public delegate void OnClickHandler(TJPlacement placement);

	public delegate void OnPurchaseRequestHandler(TJPlacement placement, TJActionRequest request, string productId);

	public delegate void OnRewardRequestHandler(TJPlacement placement, TJActionRequest request, string itemId, int quantity);

	public delegate void OnSetCurrencyBalanceSuccessHandler(TJPlacement placement);

	public delegate void OnSetCurrencyBalanceFailureHandler(TJPlacement placement, int code, string error);

	public delegate void OnSetCurrencyAmountRequiredSuccessHandler(TJPlacement placement);

	public delegate void OnSetCurrencyAmountRequiredFailureHandler(TJPlacement placement, int code, string error);

	private static Dictionary<string, WeakReference> placementDictionary;

	private string _placementName;

	private string _guid;

	internal static TapjoyAction<string> OnShowContentCalled;

	private static OnRequestSuccessHandler OnRequestSuccessInvoker;

	private static OnRequestFailureHandler OnRequestFailureInvoker;

	private static OnContentReadyHandler OnContentReadyInvoker;

	private static OnContentShowHandler OnContentShowInvoker;

	private static OnContentDismissHandler OnContentDismissInvoker;

	[Obsolete("Deprecated since 14.2.0.")]
	private static OnClickHandler OnClickInvoker;

	private static OnPurchaseRequestHandler OnPurchaseRequestInvoker;

	private static OnRewardRequestHandler OnRewardRequestInvoker;

	private static OnSetCurrencyBalanceSuccessHandler OnSetCurrencyBalanceSuccessInvoker;

	private static OnSetCurrencyBalanceFailureHandler OnSetCurrencyBalanceFailureInvoker;

	private static OnSetCurrencyAmountRequiredSuccessHandler OnSetCurrencyAmountRequiredSuccessInvoker;

	private static OnSetCurrencyAmountRequiredFailureHandler OnSetCurrencyAmountRequiredFailureInvoker;

	public static event OnRequestSuccessHandler OnRequestSuccess
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event OnRequestFailureHandler OnRequestFailure
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event OnContentReadyHandler OnContentReady
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event OnContentShowHandler OnContentShow
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event OnContentDismissHandler OnContentDismiss
	{
		add
		{
		}
		remove
		{
		}
	}

	[Obsolete("Deprecated since 14.2.0.")]
	public static event OnClickHandler OnClick
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event OnPurchaseRequestHandler OnPurchaseRequest
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event OnRewardRequestHandler OnRewardRequest
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event OnSetCurrencyBalanceSuccessHandler OnSetCurrencyBalanceSuccess
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event OnSetCurrencyBalanceFailureHandler OnSetCurrencyBalanceFailure
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event OnSetCurrencyAmountRequiredSuccessHandler OnSetCurrencyAmountRequiredSuccess
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event OnSetCurrencyAmountRequiredFailureHandler OnSetCurrencyAmountRequiredFailure
	{
		add
		{
		}
		remove
		{
		}
	}

	private TJPlacement(string placementName)
	{
	}

	~TJPlacement()
	{
	}

	public static TJPlacement CreatePlacement(string placementName)
	{
		return null;
	}

	public static void DismissContent()
	{
	}

	public void RequestContent()
	{
	}

	public void ShowContent()
	{
	}

	public bool IsContentAvailable()
	{
		return false;
	}

	public bool IsContentReady()
	{
		return false;
	}

	public string GetName()
	{
		return null;
	}

	public void SetEntryPoint(TJEntryPoint entryPoint)
	{
	}

	public void SetCurrencyBalance(string currencyId, int balance)
	{
	}

	public int GetCurrencyBalance(string currencyId)
	{
		return 0;
	}

	public void SetRequiredAmount(string currencyId, int amount)
	{
	}

	public int GetRequiredAmount(string currencyId)
	{
		return 0;
	}

	internal static void DispatchPlacementEvent(string commaDelimitedMessage)
	{
	}
}
