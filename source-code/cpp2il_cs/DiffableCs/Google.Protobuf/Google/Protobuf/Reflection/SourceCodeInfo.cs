namespace Google.Protobuf.Reflection;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class SourceCodeInfo : IExtendableMessage<SourceCodeInfo>, IMessage<SourceCodeInfo>, IMessage, IEquatable<SourceCodeInfo>, IDeepCloneable<SourceCodeInfo>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal SourceCodeInfo <.cctor>b__38_0() { }

	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	internal static class Types
	{
		[DebuggerDisplay("{ToString(),nq}")]
		internal sealed class Location : IMessage<Location>, IMessage, IEquatable<Location>, IDeepCloneable<Location>, IBufferMessage
		{
			[CompilerGenerated]
			private sealed class <>c
			{
				public static readonly <>c <>9; //Field offset: 0x0

				private static <>c() { }

				public <>c() { }

				internal Location <.cctor>b__55_0() { }

			}

			private static readonly MessageParser<Location> _parser; //Field offset: 0x0
			private static readonly FieldCodec<Int32> _repeated_path_codec; //Field offset: 0x8
			private static readonly FieldCodec<Int32> _repeated_span_codec; //Field offset: 0x10
			private static readonly string LeadingCommentsDefaultValue; //Field offset: 0x18
			private static readonly string TrailingCommentsDefaultValue; //Field offset: 0x20
			private static readonly FieldCodec<String> _repeated_leadingDetachedComments_codec; //Field offset: 0x28
			private UnknownFieldSet _unknownFields; //Field offset: 0x10
			private readonly RepeatedField<Int32> path_; //Field offset: 0x18
			private readonly RepeatedField<Int32> span_; //Field offset: 0x20
			private string leadingComments_; //Field offset: 0x28
			private string trailingComments_; //Field offset: 0x30
			private readonly RepeatedField<String> leadingDetachedComments_; //Field offset: 0x38

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor
			{
				 get { } //Length: 204
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasLeadingComments
			{
				 get { } //Length: 16
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasTrailingComments
			{
				 get { } //Length: 16
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public string LeadingComments
			{
				 get { } //Length: 100
				 set { } //Length: 124
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<String> LeadingDetachedComments
			{
				 get { } //Length: 8
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<Location> Parser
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
			public RepeatedField<Int32> Span
			{
				 get { } //Length: 8
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public string TrailingComments
			{
				 get { } //Length: 100
				 set { } //Length: 124
			}

			private static Location() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Location() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Location(Location other) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int CalculateSize() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearLeadingComments() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearTrailingComments() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override Location Clone() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(Location other) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public virtual bool Equals(object other) { }

			public static MessageDescriptor get_Descriptor() { }

			public bool get_HasLeadingComments() { }

			public bool get_HasTrailingComments() { }

			public string get_LeadingComments() { }

			public RepeatedField<String> get_LeadingDetachedComments() { }

			public static MessageParser<Location> get_Parser() { }

			public RepeatedField<Int32> get_Path() { }

			public RepeatedField<Int32> get_Span() { }

			public string get_TrailingComments() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public virtual int GetHashCode() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override void MergeFrom(Location other) { }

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

			public void set_LeadingComments(string value) { }

			public void set_TrailingComments(string value) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public virtual string ToString() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override void WriteTo(CodedOutputStream output) { }

		}


	}

	private static readonly MessageParser<SourceCodeInfo> _parser; //Field offset: 0x0
	private static readonly FieldCodec<Location> _repeated_location_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	internal ExtensionSet<SourceCodeInfo> _extensions; //Field offset: 0x18
	private readonly RepeatedField<Location> location_; //Field offset: 0x20

	private ExtensionSet<SourceCodeInfo> _Extensions
	{
		private get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 260
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Location> Location
	{
		 get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SourceCodeInfo> Parser
	{
		 get { } //Length: 88
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 76
	}

	private static SourceCodeInfo() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SourceCodeInfo() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SourceCodeInfo(SourceCodeInfo other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	public override void ClearExtension(Extension<SourceCodeInfo, TValue> extension) { }

	public override void ClearExtension(RepeatedExtension<SourceCodeInfo, TValue> extension) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override SourceCodeInfo Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(SourceCodeInfo other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	private ExtensionSet<SourceCodeInfo> get__Extensions() { }

	public static MessageDescriptor get_Descriptor() { }

	public RepeatedField<Location> get_Location() { }

	public static MessageParser<SourceCodeInfo> get_Parser() { }

	public override TValue GetExtension(Extension<SourceCodeInfo, TValue> extension) { }

	public override RepeatedField<TValue> GetExtension(RepeatedExtension<SourceCodeInfo, TValue> extension) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	public override RepeatedField<TValue> GetOrInitializeExtension(RepeatedExtension<SourceCodeInfo, TValue> extension) { }

	public override bool HasExtension(Extension<SourceCodeInfo, TValue> extension) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(SourceCodeInfo other) { }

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

	public override void SetExtension(Extension<SourceCodeInfo, TValue> extension, TValue value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

