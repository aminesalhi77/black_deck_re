namespace Facebook.Unity;

internal class CallbackManager
{
	private IDictionary<String, Object> facebookDelegates; //Field offset: 0x10
	private int nextAsyncId; //Field offset: 0x18

	public CallbackManager() { }

	public string AddFacebookDelegate(FacebookDelegate<T> callback) { }

	private static void CallCallback(object callback, IResult result) { }

	public void OnFacebookResponse(IInternalResult result) { }

	private static bool TryCallCallback(object callback, IResult result) { }

}

