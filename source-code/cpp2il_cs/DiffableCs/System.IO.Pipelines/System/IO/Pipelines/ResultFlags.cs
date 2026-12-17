namespace System.IO.Pipelines;

[Flags]
internal enum ResultFlags
{
	None = 0,
	Canceled = 1,
	Completed = 2,
}

