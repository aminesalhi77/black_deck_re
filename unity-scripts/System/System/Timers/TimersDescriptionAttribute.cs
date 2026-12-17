using System.ComponentModel;

namespace System.Timers;

[AttributeUsage(AttributeTargets.All)]
public class TimersDescriptionAttribute : DescriptionAttribute
{
	private bool replaced;

	public override string Description => null;

	public TimersDescriptionAttribute(string description)
	{
	}
}
