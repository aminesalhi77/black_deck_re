using System.Threading;

namespace System.Net;

internal class CallbackClosure
{
	private AsyncCallback _savedCallback;

	private ExecutionContext _savedContext;

	internal AsyncCallback AsyncCallback => null;

	internal ExecutionContext Context => null;

	internal CallbackClosure(ExecutionContext context, AsyncCallback callback)
	{
	}

	internal bool IsCompatible(AsyncCallback callback)
	{
		return false;
	}
}
