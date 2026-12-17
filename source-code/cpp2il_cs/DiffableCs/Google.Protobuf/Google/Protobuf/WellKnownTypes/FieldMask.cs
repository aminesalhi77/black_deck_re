namespace Google.Protobuf.WellKnownTypes;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class FieldMask : IMessage<FieldMask>, IMessage, IEquatable<FieldMask>, IDeepCloneable<FieldMask>, IBufferMessage, ICustomDiagnosticMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<String, Boolean> <>9__29_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal FieldMask <.cctor>b__47_0() { }

		internal bool <ToJson>b__29_0(string p) { }

	}

	internal sealed class MergeOptions
	{
		[CompilerGenerated]
		private bool <ReplaceMessageFields>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private bool <ReplaceRepeatedFields>k__BackingField; //Field offset: 0x11
		[CompilerGenerated]
		private bool <ReplacePrimitiveFields>k__BackingField; //Field offset: 0x12

		public bool ReplaceMessageFields
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public bool ReplacePrimitiveFields
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public bool ReplaceRepeatedFields
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public MergeOptions() { }

		[CompilerGenerated]
		public bool get_ReplaceMessageFields() { }

		[CompilerGenerated]
		public bool get_ReplacePrimitiveFields() { }

		[CompilerGenerated]
		public bool get_ReplaceRepeatedFields() { }

	}

	private static readonly MessageParser<FieldMask> _parser; //Field offset: 0x0
	private static readonly FieldCodec<String> _repeated_paths_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<String> paths_; //Field offset: 0x18

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 260
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FieldMask> Parser
	{
		 get { } //Length: 88
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<String> Paths
	{
		 get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 76
	}

	private static FieldMask() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FieldMask() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FieldMask(FieldMask other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override FieldMask Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(FieldMask other) { }

	public static FieldMask FromFieldNumbers(IEnumerable<Int32> fieldNumbers) { }

	public static FieldMask FromFieldNumbers(Int32[] fieldNumbers) { }

	public static FieldMask FromString(string value) { }

	public static FieldMask FromString(string value) { }

	public static FieldMask FromStringEnumerable(IEnumerable<String> paths) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<FieldMask> get_Parser() { }

	public RepeatedField<String> get_Paths() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	public FieldMask Intersection(FieldMask additionalMask) { }

	private static bool IsPathValid(string input) { }

	public static bool IsValid(MessageDescriptor descriptor, string path) { }

	public static bool IsValid(string path) { }

	public static bool IsValid(MessageDescriptor descriptor, FieldMask fieldMask) { }

	public static bool IsValid(FieldMask fieldMask) { }

	public void Merge(IMessage source, IMessage destination, MergeOptions options) { }

	public void Merge(IMessage source, IMessage destination) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(FieldMask other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(CodedInputStream input) { }

	public FieldMask Normalize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public override string ToDiagnosticString() { }

	internal static string ToJson(IList<String> paths, bool diagnosticOnly) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	public FieldMask Union(FieldMask[] otherMasks) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

