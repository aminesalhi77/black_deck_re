namespace NativeShareNamespace;

[Nullable(0)]
[NullableContext(1)]
public class NSShareResultCallbackAndroid : AndroidJavaProxy
{
	private readonly NSCallbackHelper callbackHelper; //Field offset: 0x20

	public NSShareResultCallbackAndroid(ShareResultCallback callback) { }

	public bool HasManagedCallback() { }

	public void OnShareCompleted(int result, string shareTarget) { }

}

