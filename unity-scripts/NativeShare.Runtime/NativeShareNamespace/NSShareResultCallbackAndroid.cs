using UnityEngine;

namespace NativeShareNamespace;

public class NSShareResultCallbackAndroid : AndroidJavaProxy
{
	private readonly NSCallbackHelper callbackHelper;

	public NSShareResultCallbackAndroid(NativeShare.ShareResultCallback callback)
		: base((string)null)
	{
	}

	public void OnShareCompleted(int result, string shareTarget)
	{
	}

	public bool HasManagedCallback()
	{
		return false;
	}
}
