namespace TapjoyUnity;

public class TJOfferwallDiscover
{
	public delegate void OnRequestSuccessHandler();

	public delegate void OnRequestFailureHandler(int code, string error);

	public delegate void OnContentReadyHandler();

	public delegate void OnContentErrorHandler(int code, string error);

	private static OnRequestSuccessHandler OnRequestSuccessInvoker;

	private static OnRequestFailureHandler OnRequestFailureInvoker;

	private static OnContentReadyHandler OnContentReadyInvoker;

	private static OnContentErrorHandler OnContentErrorInvoker;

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

	public static event OnContentErrorHandler OnContentError
	{
		add
		{
		}
		remove
		{
		}
	}

	public static void RequestOfferwallDiscover(string placementName, float height = 262f)
	{
	}

	public static void RequestOfferwallDiscover(string placementName, float left, float top, float width, float height = 262f)
	{
	}

	public static void ShowOfferwallDiscover()
	{
	}

	public static void DestroyOfferwallDiscover()
	{
	}

	internal static void DispatchOfferwallDiscoverEvent(string commaDelimitedMessage)
	{
	}
}
