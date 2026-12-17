namespace Google.Protobuf;

internal sealed class RepeatedExtensionValue : IExtensionValue, IEquatable<IExtensionValue>, IDeepCloneable<IExtensionValue>
{
	private RepeatedField<T> field; //Field offset: 0x0
	private readonly FieldCodec<T> codec; //Field offset: 0x0

	internal RepeatedExtensionValue`1(FieldCodec<T> codec) { }

	public override int CalculateSize() { }

	public override IExtensionValue Clone() { }

	public override bool Equals(IExtensionValue other) { }

	public virtual int GetHashCode() { }

	public RepeatedField<T> GetValue() { }

	private override object Google.Protobuf.IExtensionValue.GetValue() { }

	public override void MergeFrom(ref ParseContext ctx) { }

	public override void MergeFrom(IExtensionValue value) { }

	public override void WriteTo(ref WriteContext ctx) { }

}

