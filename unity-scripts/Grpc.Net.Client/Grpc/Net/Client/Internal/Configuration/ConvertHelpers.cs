using System;
using Grpc.Core;

namespace Grpc.Net.Client.Internal.Configuration;

internal static class ConvertHelpers
{
	public static string ConvertStatusCode(StatusCode statusCode)
	{
		return null;
	}

	public static StatusCode ConvertStatusCode(string statusCode)
	{
		return StatusCode.OK;
	}

	public static TimeSpan? ConvertDurationText(string? text)
	{
		return null;
	}

	public static string? ToDurationText(TimeSpan? value)
	{
		return null;
	}
}
