namespace Google.Protobuf.Reflection;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class GeneratedCodeInfo : IMessage<GeneratedCodeInfo>, IMessage, IEquatable<GeneratedCodeInfo>, IDeepCloneable<GeneratedCodeInfo>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal GeneratedCodeInfo <.cctor>b__28_0() { }

	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	internal static class Types
	{
		[DebuggerDisplay("{ToString(),nq}")]
		internal sealed class Annotation : IMessage<Annotation>, IMessage, IEquatable<Annotation>, IDeepCloneable<Annotation>, IBufferMessage
		{
			[CompilerGenerated]
			private sealed class <>c
			{
				public static readonly <>c <>9; //Field offset: 0x0

				private static <>c() { }

				public <>c() { }

				internal Annotation <.cctor>b__65_0() { }

			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			internal static class Types
			{
				internal enum Semantic
				{
					None = 0,
					Set = 1,
					Alias = 2,
				}


			}

			private static readonly MessageParser<Annotation> _parser; //Field offset: 0x0
			private static readonly FieldCodec<Int32> _repeated_path_codec; //Field offset: 0x8
			private static readonly string SourceFileDefaultValue; //Field offset: 0x10
			private static readonly int BeginDefaultValue; //Field offset: 0x18
			private static readonly int EndDefaultValue; //Field offset: 0x1C
			private static readonly Semantic SemanticDefaultValue; //Field offset: 0x20
			private UnknownFieldSet _unknownFields; //Field offset: 0x10
			private int _hasBits0; //Field offset: 0x18
			private readonly RepeatedField<Int32> path_; //Field offset: 0x20
			private string sourceFile_; //Field offset: 0x28
			private int begin_; //Field offset: 0x30
			private int end_; //Field offset: 0x34
			private Semantic semantic_; //Field offset: 0x38

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int Begin
			{
				 get { } //Length: 112
				 set { } //Length: 20
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor
			{
				 get { } //Length: 204
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int End
			{
				 get { } //Length: 112
				 set { } //Length: 20
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasBegin
			{
				 get { } //Length: 12
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasEnd
			{
				 get { } //Length: 12
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasSemantic
			{
				 get { } //Length: 12
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasSourceFile
			{
				 get { } //Length: 16
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<Annotation> Parser
			{
				 get { } //Length: 88
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<Int32> Path
			{
				 get { } //Length: 8
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
			{
				private get { } //Length: 76
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Semantic Semantic
			{
				 get { } //Length: 112
				 set { } //Length: 20
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public string SourceFile
			{
				 get { } //Length: 100
				 set { } //Length: 124
			}

			private static Annotation() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Annotation() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Annotation(Annotation other) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int CalculateSize() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearBegin() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearEnd() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearSemantic() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearSourceFile() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override Annotation Clone() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public virtual bool Equals(object other) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(Annotation other) { }

			public int get_Begin() { }

			public static MessageDescriptor get_Descriptor() { }

			public int get_End() { }

			public bool get_HasBegin() { }

			public bool get_HasEnd() { }

			public bool get_HasSemantic() { }

			public bool get_HasSourceFile() { }

			public static MessageParser<Annotation> get_Parser() { }

			public RepeatedField<Int32> get_Path() { }

			public Semantic get_Semantic() { }

			public string get_SourceFile() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public virtual int GetHashCode() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override void MergeFrom(Annotation other) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override void MergeFrom(CodedInputStream input) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

			private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

			public void set_Begin(int value) { }

			public void set_End(int value) { }

			public void set_Semantic(Semantic value) { }

			public void set_SourceFile(string value) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public virtual string ToString() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override void WriteTo(CodedOutputStream output) { }

		}


	}

	private static readonly MessageParser<GeneratedCodeInfo> _parser; //Field offset: 0x0
	private static readonly FieldCodec<Annotation> _repeated_annotation_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<Annotation> annotation_; //Field offset: 0x18

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Annotation> Annotation
	{
		 get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 260
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GeneratedCodeInfo> Parser
	{
		 get { } //Length: 88
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 76
	}

	private static GeneratedCodeInfo() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GeneratedCodeInfo() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GeneratedCodeInfo(GeneratedCodeInfo other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override GeneratedCodeInfo Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(GeneratedCodeInfo other) { }

	public RepeatedField<Annotation> get_Annotation() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<GeneratedCodeInfo> get_Parser() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(GeneratedCodeInfo other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

