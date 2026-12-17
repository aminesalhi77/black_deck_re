using System;

namespace ProtoBuf;

public static class BclHelpers
{
	internal static readonly DateTime EpochOrigin;

	public static void WriteTimeSpan(TimeSpan timeSpan, ProtoWriter dest)
	{
	}

	public static TimeSpan ReadTimeSpan(ProtoReader source)
	{
		return default;
	}

	public static DateTime ReadDateTime(ProtoReader source)
	{
		return default;
	}

	public static void WriteDateTime(DateTime value, ProtoWriter dest)
	{
	}

	private static long ReadTimeSpanTicks(ProtoReader source)
	{
		return 0L;
	}

	public static decimal ReadDecimal(ProtoReader reader)
	{
		return 0m;
	}

	public static void WriteDecimal(decimal value, ProtoWriter writer)
	{
	}

	public static void WriteGuid(Guid value, ProtoWriter dest)
	{
	}

	public static Guid ReadGuid(ProtoReader source)
	{
		return default;
	}
}
