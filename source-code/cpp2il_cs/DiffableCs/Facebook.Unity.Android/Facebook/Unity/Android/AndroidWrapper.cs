namespace Facebook.Unity.Android;

internal class AndroidWrapper : IAndroidWrapper
{
	private const string FacebookJavaClassName = "com.facebook.unity.FB"; //Field offset: 0x0
	private AndroidJavaClass facebookJavaClass; //Field offset: 0x10

	public AndroidWrapper() { }

	public override void CallStatic(string methodName, Object[] args) { }

	public override T CallStatic(string methodName) { }

}

