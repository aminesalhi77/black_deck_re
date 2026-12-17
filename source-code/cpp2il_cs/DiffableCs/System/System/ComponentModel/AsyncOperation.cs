namespace System.ComponentModel;

public sealed class AsyncOperation
{
	private readonly SynchronizationContext _syncContext; //Field offset: 0x10
	private readonly object _userSuppliedState; //Field offset: 0x18
	private bool _alreadyCompleted; //Field offset: 0x20

	public SynchronizationContext SynchronizationContext
	{
		 get { } //Length: 8
	}

	public object UserSuppliedState
	{
		 get { } //Length: 8
	}

	private AsyncOperation(object userSuppliedState, SynchronizationContext syncContext) { }

	internal AsyncOperation() { }

	internal static AsyncOperation CreateOperation(object userSuppliedState, SynchronizationContext syncContext) { }

	protected virtual void Finalize() { }

	public SynchronizationContext get_SynchronizationContext() { }

	public object get_UserSuppliedState() { }

	public void OperationCompleted() { }

	private void OperationCompletedCore() { }

	public void Post(SendOrPostCallback d, object arg) { }

	private void PostCore(SendOrPostCallback d, object arg, bool markCompleted) { }

	public void PostOperationCompleted(SendOrPostCallback d, object arg) { }

	private void VerifyDelegateNotNull(SendOrPostCallback d) { }

	private void VerifyNotCompleted() { }

}

