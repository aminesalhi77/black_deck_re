namespace System.ComponentModel;

internal static class CompModSwitches
{
	private static BooleanSwitch commonDesignerServices; //Field offset: 0x0
	private static TraceSwitch eventLog; //Field offset: 0x8

	public static BooleanSwitch CommonDesignerServices
	{
		 get { } //Length: 220
	}

	public static TraceSwitch EventLog
	{
		 get { } //Length: 212
	}

	public static BooleanSwitch get_CommonDesignerServices() { }

	public static TraceSwitch get_EventLog() { }

}

