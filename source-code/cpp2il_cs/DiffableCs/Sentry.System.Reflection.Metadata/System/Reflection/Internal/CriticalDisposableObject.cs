namespace System.Reflection.Internal;

internal abstract class CriticalDisposableObject : CriticalFinalizerObject, IDisposable
{

	protected CriticalDisposableObject() { }

	public override void Dispose() { }

	protected virtual void Finalize() { }

	protected abstract void Release() { }

}

