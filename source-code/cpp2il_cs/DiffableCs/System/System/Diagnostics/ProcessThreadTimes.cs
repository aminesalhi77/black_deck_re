namespace System.Diagnostics;

internal class ProcessThreadTimes
{
	internal long create; //Field offset: 0x10
	internal long exit; //Field offset: 0x18
	internal long kernel; //Field offset: 0x20
	internal long user; //Field offset: 0x28

	public DateTime StartTime
	{
		 get { } //Length: 92
	}

	public ProcessThreadTimes() { }

	public DateTime get_StartTime() { }

}

