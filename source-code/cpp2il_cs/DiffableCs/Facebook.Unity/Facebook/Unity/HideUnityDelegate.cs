namespace Facebook.Unity;

public sealed class HideUnityDelegate : MulticastDelegate
{

	public HideUnityDelegate(object object, IntPtr method) { }

	public override void Invoke(bool isUnityShown) { }

}

