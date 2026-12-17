namespace ProtoBuf;

public static class BclHelpers
{
	internal static readonly DateTime EpochOrigin; //Field offset: 0x0

	private static BclHelpers() { }

	public static DateTime ReadDateTime(ProtoReader source) { }

	public static decimal ReadDecimal(ProtoReader reader) { }

	public static Guid ReadGuid(ProtoReader source) { }

	public static TimeSpan ReadTimeSpan(ProtoReader source) { }

	private static long ReadTimeSpanTicks(ProtoReader source) { }

	public static void WriteDateTime(DateTime value, ProtoWriter dest) { }

	public static void WriteDecimal(decimal value, ProtoWriter writer) { }

	public static void WriteGuid(Guid value, ProtoWriter dest) { }

	public static void WriteTimeSpan(TimeSpan timeSpan, ProtoWriter dest) { }

}

