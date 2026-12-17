namespace Facebook.Unity.Mobile.Android;

internal interface IAndroidWrapper
{

	public T CallStatic(string methodName) { }

	public void CallStatic(string methodName, Object[] args) { }

}

