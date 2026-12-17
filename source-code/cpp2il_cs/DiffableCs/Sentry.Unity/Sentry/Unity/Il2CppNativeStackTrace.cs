namespace Sentry.Unity;

public sealed class Il2CppNativeStackTrace : MulticastDelegate
{

	public Il2CppNativeStackTrace(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(IntPtr exc, out IntPtr addresses, out int numFrames, out string imageUUID, out string imageName, AsyncCallback callback, object object) { }

	[NullableContext(2)]
	public override void EndInvoke(out IntPtr addresses, out int numFrames, out string imageUUID, out string imageName, IAsyncResult result) { }

	[NullableContext(2)]
	public override void Invoke(IntPtr exc, out IntPtr addresses, out int numFrames, out string imageUUID, out string imageName) { }

}

