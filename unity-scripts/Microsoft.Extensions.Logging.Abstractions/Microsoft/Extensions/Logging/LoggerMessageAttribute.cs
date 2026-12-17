using System;
using System.Runtime.CompilerServices;

namespace Microsoft.Extensions.Logging;

[AttributeUsage(AttributeTargets.Method)]
public sealed class LoggerMessageAttribute : Attribute
{
	[CompilerGenerated]
	private string EventName__BackingField;

	public int EventId { set; }

	public string? EventName
	{
		[CompilerGenerated]
		set
		{
			EventName__BackingField = value;
		}
	}

	public LogLevel Level { set; }

	public string Message { set; }
}
