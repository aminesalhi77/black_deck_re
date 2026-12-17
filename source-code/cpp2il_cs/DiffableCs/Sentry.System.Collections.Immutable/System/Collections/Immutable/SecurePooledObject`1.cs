namespace System.Collections.Immutable;

internal class SecurePooledObject
{
	private readonly T _value; //Field offset: 0x0
	private int _owner; //Field offset: 0x0

	internal int Owner
	{
		internal get { } //Length: 8
		internal set { } //Length: 8
	}

	[NullableContext(1)]
	internal SecurePooledObject`1(T newValue) { }

	internal int get_Owner() { }

	internal bool IsOwned(ref TCaller caller) { }

	internal void set_Owner(int value) { }

	internal bool TryUse(ref TCaller caller, out T value) { }

	internal T Use(ref TCaller caller) { }

}

