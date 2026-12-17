namespace System.Net;

internal class CallbackClosure
{
	private AsyncCallback _savedCallback; //Field offset: 0x10
	private ExecutionContext _savedContext; //Field offset: 0x18

	internal AsyncCallback AsyncCallback
	{
		internal get { } //Length: 8
	}

	internal ExecutionContext Context
	{
		internal get { } //Length: 8
	}

	internal CallbackClosure(ExecutionContext context, AsyncCallback callback) { }

	internal AsyncCallback get_AsyncCallback() { }

	internal ExecutionContext get_Context() { }

	internal bool IsCompatible(AsyncCallback callback) { }

}

