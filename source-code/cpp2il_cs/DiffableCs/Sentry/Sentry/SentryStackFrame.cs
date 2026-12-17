namespace Sentry;

[DebuggerDisplay("{Function}")]
[Nullable(0)]
[NullableContext(2)]
public sealed class SentryStackFrame : ISentryJsonSerializable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<JsonElement, String> <>9__93_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<JsonElement, String> <>9__93_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<JsonElement, Int32> <>9__93_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		[NullableContext(1)]
		internal PrefixOrPatternMatcher <.cctor>b__95_0() { }

		[NullableContext(1)]
		internal DelimitedPrefixOrPatternMatcher <.cctor>b__95_1() { }

		[NullableContext(0)]
		internal string <FromJson>b__93_0(JsonElement j) { }

		[NullableContext(0)]
		internal string <FromJson>b__93_1(JsonElement j) { }

		internal int <FromJson>b__93_2(JsonElement j) { }

	}

	[Nullable(1)]
	private static readonly Lazy<PrefixOrPatternMatcher> LazyModuleMatcher; //Field offset: 0x0
	[Nullable(1)]
	private static readonly Lazy<DelimitedPrefixOrPatternMatcher> LazyFunctionMatcher; //Field offset: 0x8
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private List<String> <InternalPreContext>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private List<String> <InternalPostContext>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private Dictionary<String, String> <InternalVars>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private List<Int32> <InternalFramesOmitted>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <IsCodeLocation>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <FileName>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private string <Function>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private string <Module>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private Nullable<Int32> <LineNumber>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private Nullable<Int32> <ColumnNumber>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private string <AbsolutePath>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private string <ContextLine>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private Nullable<Boolean> <InApp>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private string <Package>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private string <Platform>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private Nullable<Int64> <ImageAddress>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private Nullable<Int64> <SymbolAddress>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private Nullable<Int64> <InstructionAddress>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private string <AddressMode>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private Nullable<Int64> <FunctionId>k__BackingField; //Field offset: 0xC0

	public string AbsolutePath
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string AddressMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Int32> ColumnNumber
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string ContextLine
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string FileName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string Function
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Int64> FunctionId
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Int64> ImageAddress
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Boolean> InApp
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Int64> InstructionAddress
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal List<Int32> InternalFramesOmitted
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	internal List<String> InternalPostContext
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	internal List<String> InternalPreContext
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	internal Dictionary<String, String> InternalVars
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	internal bool IsCodeLocation
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	public Nullable<Int32> LineNumber
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string Module
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string Package
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string Platform
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Int64> SymbolAddress
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		 set { } //Length: 8
	}

	private static SentryStackFrame() { }

	public SentryStackFrame() { }

	[NullableContext(1)]
	private void ConfigureAppFrame(SentryOptions options, string parameter, IStringOrRegexMatcher matcher) { }

	[NullableContext(1)]
	public void ConfigureAppFrame(SentryOptions options) { }

	[NullableContext(1)]
	public static SentryStackFrame FromJson(JsonElement json) { }

	[CompilerGenerated]
	public string get_AbsolutePath() { }

	[CompilerGenerated]
	public string get_AddressMode() { }

	[CompilerGenerated]
	public Nullable<Int32> get_ColumnNumber() { }

	[CompilerGenerated]
	public string get_ContextLine() { }

	[CompilerGenerated]
	public string get_FileName() { }

	[CompilerGenerated]
	public string get_Function() { }

	[CompilerGenerated]
	public Nullable<Int64> get_FunctionId() { }

	[CompilerGenerated]
	public Nullable<Int64> get_ImageAddress() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_InApp() { }

	[CompilerGenerated]
	public Nullable<Int64> get_InstructionAddress() { }

	[CompilerGenerated]
	internal List<Int32> get_InternalFramesOmitted() { }

	[CompilerGenerated]
	internal List<String> get_InternalPostContext() { }

	[CompilerGenerated]
	internal List<String> get_InternalPreContext() { }

	[CompilerGenerated]
	internal Dictionary<String, String> get_InternalVars() { }

	[CompilerGenerated]
	internal bool get_IsCodeLocation() { }

	[CompilerGenerated]
	public Nullable<Int32> get_LineNumber() { }

	[CompilerGenerated]
	public string get_Module() { }

	[CompilerGenerated]
	public string get_Package() { }

	[CompilerGenerated]
	public string get_Platform() { }

	[CompilerGenerated]
	public Nullable<Int64> get_SymbolAddress() { }

	[CompilerGenerated]
	public void set_AbsolutePath(string value) { }

	[CompilerGenerated]
	public void set_AddressMode(string value) { }

	[CompilerGenerated]
	public void set_ColumnNumber(Nullable<Int32> value) { }

	[CompilerGenerated]
	public void set_ContextLine(string value) { }

	[CompilerGenerated]
	public void set_FileName(string value) { }

	[CompilerGenerated]
	public void set_Function(string value) { }

	[CompilerGenerated]
	public void set_FunctionId(Nullable<Int64> value) { }

	[CompilerGenerated]
	public void set_ImageAddress(Nullable<Int64> value) { }

	[CompilerGenerated]
	public void set_InApp(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_InstructionAddress(Nullable<Int64> value) { }

	[CompilerGenerated]
	private void set_InternalFramesOmitted(List<Int32> value) { }

	[CompilerGenerated]
	private void set_InternalPostContext(List<String> value) { }

	[CompilerGenerated]
	private void set_InternalPreContext(List<String> value) { }

	[CompilerGenerated]
	private void set_InternalVars(Dictionary<String, String> value) { }

	[CompilerGenerated]
	public void set_LineNumber(Nullable<Int32> value) { }

	[CompilerGenerated]
	public void set_Module(string value) { }

	[CompilerGenerated]
	public void set_Package(string value) { }

	[CompilerGenerated]
	public void set_Platform(string value) { }

	[CompilerGenerated]
	public void set_SymbolAddress(Nullable<Int64> value) { }

	[NullableContext(1)]
	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

