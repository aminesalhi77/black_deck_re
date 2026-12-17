namespace System.Text.Json;

[DebuggerDisplay("Path:{PropertyPath()} Current: ConverterStrategy.{ConverterStrategy.JsonTypeInfo.PropertyInfoForTypeInfo.ConverterStrategy}, {Current.JsonTypeInfo.Type.Name}")]
internal struct WriteStack
{
	public WriteStackFrame Current; //Field offset: 0x0
	private WriteStackFrame[] _stack; //Field offset: 0x60
	private int _count; //Field offset: 0x68
	private int _continuationCount; //Field offset: 0x6C
	public CancellationToken CancellationToken; //Field offset: 0x70
	public bool SuppressFlush; //Field offset: 0x78
	public Task PendingTask; //Field offset: 0x80
	public List<IAsyncDisposable> CompletedAsyncDisposables; //Field offset: 0x88
	public int FlushThreshold; //Field offset: 0x90
	public ReferenceResolver ReferenceResolver; //Field offset: 0x98
	public bool SupportContinuation; //Field offset: 0xA0
	public string BoxedStructReferenceId; //Field offset: 0xA8

	public bool IsContinuation
	{
		 get { } //Length: 16
	}

	[CompilerGenerated]
	internal static void <DisposePendingDisposablesOnException>g__DisposeFrame|21_0(IEnumerator collectionEnumerator, ref Exception exception) { }

	[CompilerGenerated]
	internal static void <PropertyPath>g__AppendPropertyName|23_1(StringBuilder sb, string propertyName) { }

	[CompilerGenerated]
	internal static void <PropertyPath>g__AppendStackFrame|23_0(StringBuilder sb, ref WriteStackFrame frame) { }

	public void AddCompletedAsyncDisposable(IAsyncDisposable asyncDisposable) { }

	public void DisposePendingDisposablesOnException() { }

	private void EnsurePushCapacity() { }

	public bool get_IsContinuation() { }

	public JsonConverter Initialize(Type type, JsonSerializerOptions options, bool supportContinuation) { }

	internal JsonConverter Initialize(JsonTypeInfo jsonTypeInfo, bool supportContinuation) { }

	public void Pop(bool success) { }

	public string PropertyPath() { }

	public void Push() { }

}

