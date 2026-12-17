namespace Sentry.Internal;

[NullableContext(2)]
internal interface IStackFrame
{

	public StackFrame Frame
	{
		 get { } //Length: 0
	}

	public StackFrame get_Frame() { }

	public int GetFileColumnNumber() { }

	public int GetFileLineNumber() { }

	public string GetFileName() { }

	public int GetILOffset() { }

	public MethodBase GetMethod() { }

}

