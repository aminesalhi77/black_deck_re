namespace Google.Protobuf;

public sealed class RepeatedExtension : Extension
{
	private readonly FieldCodec<TValue> codec; //Field offset: 0x0

	internal virtual bool IsRepeated
	{
		internal get { } //Length: 8
	}

	internal virtual Type TargetType
	{
		internal get { } //Length: 100
	}

	internal virtual IExtensionValue CreateValue() { }

	internal virtual bool get_IsRepeated() { }

	internal virtual Type get_TargetType() { }

}

