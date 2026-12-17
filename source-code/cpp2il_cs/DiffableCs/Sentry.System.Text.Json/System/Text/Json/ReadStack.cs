namespace System.Text.Json;

[DebuggerDisplay("Path:{JsonPath()} Current: ConverterStrategy.{Current.JsonTypeInfo.PropertyInfoForTypeInfo.ConverterStrategy}, {Current.JsonTypeInfo.Type.Name}")]
internal struct ReadStack
{
	internal static readonly Char[] SpecialCharacters; //Field offset: 0x0
	public ReadStackFrame Current; //Field offset: 0x0
	private ReadStackFrame[] _stack; //Field offset: 0x78
	private int _count; //Field offset: 0x80
	private int _continuationCount; //Field offset: 0x84
	private List<ArgumentState> _ctorArgStateCache; //Field offset: 0x88
	public long BytesConsumed; //Field offset: 0x90
	public bool ReadAhead; //Field offset: 0x98
	public ReferenceResolver ReferenceResolver; //Field offset: 0xA0
	public bool SupportContinuation; //Field offset: 0xA8
	public bool UseFastPath; //Field offset: 0xA9

	private static ReadStack() { }

}

