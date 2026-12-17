namespace TapjoyUnity;

[Nullable(0)]
[NullableContext(1)]
public class TJOfferwallDiscover
{
	[NullableContext(0)]
	internal sealed class OnContentErrorHandler : MulticastDelegate
	{

		public OnContentErrorHandler(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(int code, string error, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		[NullableContext(1)]
		public override void Invoke(int code, string error) { }

	}

	[NullableContext(0)]
	internal sealed class OnContentReadyHandler : MulticastDelegate
	{

		public OnContentReadyHandler(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke() { }

	}

	[NullableContext(0)]
	internal sealed class OnRequestFailureHandler : MulticastDelegate
	{

		public OnRequestFailureHandler(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(int code, string error, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		[NullableContext(1)]
		public override void Invoke(int code, string error) { }

	}

	[NullableContext(0)]
	internal sealed class OnRequestSuccessHandler : MulticastDelegate
	{

		public OnRequestSuccessHandler(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke() { }

	}

	private static OnRequestSuccessHandler OnRequestSuccessInvoker; //Field offset: 0x0
	private static OnRequestFailureHandler OnRequestFailureInvoker; //Field offset: 0x8
	private static OnContentReadyHandler OnContentReadyInvoker; //Field offset: 0x10
	private static OnContentErrorHandler OnContentErrorInvoker; //Field offset: 0x18

	public static event OnContentErrorHandler OnContentError
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public static event OnContentReadyHandler OnContentReady
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public static event OnRequestFailureHandler OnRequestFailure
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public static event OnRequestSuccessHandler OnRequestSuccess
	{
		 add { } //Length: 184
		 remove { } //Length: 184
	}

	public TJOfferwallDiscover() { }

	public static void add_OnContentError(OnContentErrorHandler value) { }

	public static void add_OnContentReady(OnContentReadyHandler value) { }

	public static void add_OnRequestFailure(OnRequestFailureHandler value) { }

	public static void add_OnRequestSuccess(OnRequestSuccessHandler value) { }

	public static void DestroyOfferwallDiscover() { }

	internal static void DispatchOfferwallDiscoverEvent(string commaDelimitedMessage) { }

	public static void remove_OnContentError(OnContentErrorHandler value) { }

	public static void remove_OnContentReady(OnContentReadyHandler value) { }

	public static void remove_OnRequestFailure(OnRequestFailureHandler value) { }

	public static void remove_OnRequestSuccess(OnRequestSuccessHandler value) { }

	public static void RequestOfferwallDiscover(string placementName, float height = 262) { }

	public static void RequestOfferwallDiscover(string placementName, float left, float top, float width, float height = 262) { }

	public static void ShowOfferwallDiscover() { }

}

