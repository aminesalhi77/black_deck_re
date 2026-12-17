namespace Google.Protobuf;

public interface IExtendableMessage : IMessage<T>, IMessage, IEquatable<T>, IDeepCloneable<T>
{

	public void ClearExtension(Extension<T, TValue> extension) { }

	public TValue GetExtension(Extension<T, TValue> extension) { }

	public RepeatedField<TValue> GetExtension(RepeatedExtension<T, TValue> extension) { }

	public RepeatedField<TValue> GetOrInitializeExtension(RepeatedExtension<T, TValue> extension) { }

	public bool HasExtension(Extension<T, TValue> extension) { }

	public void SetExtension(Extension<T, TValue> extension, TValue value) { }

}

