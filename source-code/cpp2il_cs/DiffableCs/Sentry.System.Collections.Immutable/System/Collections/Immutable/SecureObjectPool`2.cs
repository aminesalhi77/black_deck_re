namespace System.Collections.Immutable;

[Nullable(0)]
[NullableContext(1)]
internal class SecureObjectPool
{

	public SecureObjectPool`2() { }

	public SecurePooledObject<T> PrepNew(TCaller caller, T newValue) { }

	public void TryAdd(TCaller caller, SecurePooledObject<T> item) { }

	public bool TryTake(TCaller caller, out SecurePooledObject<T>& item) { }

}

