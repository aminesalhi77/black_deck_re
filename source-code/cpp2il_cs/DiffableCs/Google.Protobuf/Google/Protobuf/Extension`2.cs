namespace Google.Protobuf;

public sealed class Extension : Extension
{
	private readonly FieldCodec<TValue> codec; //Field offset: 0x0

	internal TValue DefaultValue
	{
		internal get { } //Length: 24
	}

	internal virtual bool IsRepeated
	{
		internal get { } //Length: 8
	}

	internal virtual Type TargetType
	{
		internal get { } //Length: 100
	}

	public Extension`2(int fieldNumber, FieldCodec<TValue> codec) { }

	internal virtual IExtensionValue CreateValue() { }

	internal TValue get_DefaultValue() { }

	internal virtual bool get_IsRepeated() { }

	internal virtual Type get_TargetType() { }

}

