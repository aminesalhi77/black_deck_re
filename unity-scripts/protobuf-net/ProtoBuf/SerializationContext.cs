using System.Runtime.Serialization;

namespace ProtoBuf;

public sealed class SerializationContext
{
	private bool frozen;

	private object context;

	private static readonly SerializationContext @default;

	private StreamingContextStates state;

	public object Context
	{
		set
		{
		}
	}

	internal static SerializationContext Default => null;

	public StreamingContextStates State
	{
		set
		{
		}
	}

	internal void Freeze()
	{
	}

	private void ThrowIfFrozen()
	{
	}

	static SerializationContext()
	{
	}

	public static implicit operator StreamingContext(SerializationContext ctx)
	{
		return default;
	}

	public static implicit operator SerializationContext(StreamingContext ctx)
	{
		return null;
	}
}
