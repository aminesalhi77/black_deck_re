namespace System.Diagnostics;

[Nullable(0)]
[NullableContext(1)]
internal class EnhancedStackFrame : StackFrame
{
	[Nullable(2)]
	private readonly string _fileName; //Field offset: 0x48
	private readonly int _lineNumber; //Field offset: 0x50
	private readonly int _colNumber; //Field offset: 0x54
	[CompilerGenerated]
	private readonly StackFrame <StackFrame>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly ResolvedMethod <MethodInfo>k__BackingField; //Field offset: 0x60

	internal bool IsRecursive
	{
		internal set { } //Length: 36
	}

	public ResolvedMethod MethodInfo
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public StackFrame StackFrame
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal EnhancedStackFrame(StackFrame stackFrame, ResolvedMethod methodInfo, string fileName, int lineNumber, int colNumber) { }

	[CompilerGenerated]
	public ResolvedMethod get_MethodInfo() { }

	[CompilerGenerated]
	public StackFrame get_StackFrame() { }

	public virtual int GetFileColumnNumber() { }

	public virtual int GetFileLineNumber() { }

	[NullableContext(2)]
	public virtual string GetFileName() { }

	public virtual int GetILOffset() { }

	[NullableContext(2)]
	public virtual MethodBase GetMethod() { }

	public virtual int GetNativeOffset() { }

	internal bool IsEquivalent(ResolvedMethod methodInfo, string fileName, int lineNumber, int colNumber) { }

	internal void set_IsRecursive(bool value) { }

	public virtual string ToString() { }

}

