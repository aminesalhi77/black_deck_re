namespace ProtoBuf;

public sealed class SerializationContext
{
	private static readonly SerializationContext default; //Field offset: 0x0
	private bool frozen; //Field offset: 0x10
	private object context; //Field offset: 0x18
	private StreamingContextStates state; //Field offset: 0x20

	public object Context
	{
		 set { } //Length: 72
	}

	internal static SerializationContext Default
	{
		internal get { } //Length: 88
	}

	public StreamingContextStates State
	{
		 set { } //Length: 48
	}

	private static SerializationContext() { }

	public SerializationContext() { }

	internal void Freeze() { }

	internal static SerializationContext get_Default() { }

	public static StreamingContext op_Implicit(SerializationContext ctx) { }

	public static SerializationContext op_Implicit(StreamingContext ctx) { }

	public void set_Context(object value) { }

	public void set_State(StreamingContextStates value) { }

	private void ThrowIfFrozen() { }

}

