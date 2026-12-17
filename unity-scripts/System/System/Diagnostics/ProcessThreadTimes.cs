namespace System.Diagnostics;

internal class ProcessThreadTimes
{
	internal long create;

	internal long exit;

	internal long kernel;

	internal long user;

	public DateTime StartTime => default;
}
