namespace Google.Protobuf;

internal sealed class ExtensionValue : IExtensionValue, IEquatable<IExtensionValue>, IDeepCloneable<IExtensionValue>
{
	private T field; //Field offset: 0x0
	private readonly FieldCodec<T> codec; //Field offset: 0x0

	internal ExtensionValue`1(FieldCodec<T> codec) { }

	public override int CalculateSize() { }

	public override IExtensionValue Clone() { }

	public override bool Equals(IExtensionValue other) { }

	public virtual int GetHashCode() { }

	public T GetValue() { }

	private override object Google.Protobuf.IExtensionValue.GetValue() { }

	public override void MergeFrom(ref ParseContext ctx) { }

	public override void MergeFrom(IExtensionValue value) { }

	public void SetValue(T value) { }

	public override void WriteTo(ref WriteContext ctx) { }

}

