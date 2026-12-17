namespace Google.Protobuf.Reflection;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class UninterpretedOption : IMessage<UninterpretedOption>, IMessage, IEquatable<UninterpretedOption>, IDeepCloneable<UninterpretedOption>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal UninterpretedOption <.cctor>b__83_0() { }

	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	internal static class Types
	{
		[DebuggerDisplay("{ToString(),nq}")]
		internal sealed class NamePart : IMessage<NamePart>, IMessage, IEquatable<NamePart>, IDeepCloneable<NamePart>, IBufferMessage
		{
			[CompilerGenerated]
			private sealed class <>c
			{
				public static readonly <>c <>9; //Field offset: 0x0

				private static <>c() { }

				public <>c() { }

				internal NamePart <.cctor>b__41_0() { }

			}

			private static readonly MessageParser<NamePart> _parser; //Field offset: 0x0
			private static readonly string NamePart_DefaultValue; //Field offset: 0x8
			private static readonly bool IsExtensionDefaultValue; //Field offset: 0x10
			private UnknownFieldSet _unknownFields; //Field offset: 0x10
			private int _hasBits0; //Field offset: 0x18
			private string namePart_; //Field offset: 0x20
			private bool isExtension_; //Field offset: 0x28

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor
			{
				 get { } //Length: 204
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasIsExtension
			{
				 get { } //Length: 12
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasNamePart_
			{
				 get { } //Length: 16
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool IsExtension
			{
				 get { } //Length: 112
				 set { } //Length: 24
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public string NamePart_
			{
				 get { } //Length: 100
				 set { } //Length: 124
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<NamePart> Parser
			{
				 get { } //Length: 88
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
			{
				private get { } //Length: 76
			}

			private static NamePart() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NamePart() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NamePart(NamePart other) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int CalculateSize() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearIsExtension() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearNamePart_() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override NamePart Clone() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(NamePart other) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public virtual bool Equals(object other) { }

			public static MessageDescriptor get_Descriptor() { }

			public bool get_HasIsExtension() { }

			public bool get_HasNamePart_() { }

			public bool get_IsExtension() { }

			public string get_NamePart_() { }

			public static MessageParser<NamePart> get_Parser() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public virtual int GetHashCode() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override void MergeFrom(NamePart other) { }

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

			public void set_IsExtension(bool value) { }

			public void set_NamePart_(string value) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public virtual string ToString() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override void WriteTo(CodedOutputStream output) { }

		}


	}

	private static readonly MessageParser<UninterpretedOption> _parser; //Field offset: 0x0
	private static readonly FieldCodec<NamePart> _repeated_name_codec; //Field offset: 0x8
	private static readonly string IdentifierValueDefaultValue; //Field offset: 0x10
	private static readonly ulong PositiveIntValueDefaultValue; //Field offset: 0x18
	private static readonly long NegativeIntValueDefaultValue; //Field offset: 0x20
	private static readonly double DoubleValueDefaultValue; //Field offset: 0x28
	private static readonly ByteString StringValueDefaultValue; //Field offset: 0x30
	private static readonly string AggregateValueDefaultValue; //Field offset: 0x38
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private int _hasBits0; //Field offset: 0x18
	private readonly RepeatedField<NamePart> name_; //Field offset: 0x20
	private string identifierValue_; //Field offset: 0x28
	private ulong positiveIntValue_; //Field offset: 0x30
	private long negativeIntValue_; //Field offset: 0x38
	private double doubleValue_; //Field offset: 0x40
	private ByteString stringValue_; //Field offset: 0x48
	private string aggregateValue_; //Field offset: 0x50

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string AggregateValue
	{
		 get { } //Length: 100
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 260
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public double DoubleValue
	{
		 get { } //Length: 112
		 set { } //Length: 20
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAggregateValue
	{
		 get { } //Length: 16
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDoubleValue
	{
		 get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasIdentifierValue
	{
		 get { } //Length: 16
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNegativeIntValue
	{
		 get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPositiveIntValue
	{
		 get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasStringValue
	{
		 get { } //Length: 96
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string IdentifierValue
	{
		 get { } //Length: 100
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<NamePart> Name
	{
		 get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long NegativeIntValue
	{
		 get { } //Length: 112
		 set { } //Length: 20
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<UninterpretedOption> Parser
	{
		 get { } //Length: 88
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 76
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong PositiveIntValue
	{
		 get { } //Length: 112
		 set { } //Length: 20
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ByteString StringValue
	{
		 get { } //Length: 100
		 set { } //Length: 124
	}

	private static UninterpretedOption() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UninterpretedOption(UninterpretedOption other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UninterpretedOption() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAggregateValue() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDoubleValue() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearIdentifierValue() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNegativeIntValue() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPositiveIntValue() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearStringValue() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override UninterpretedOption Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(UninterpretedOption other) { }

	public string get_AggregateValue() { }

	public static MessageDescriptor get_Descriptor() { }

	public double get_DoubleValue() { }

	public bool get_HasAggregateValue() { }

	public bool get_HasDoubleValue() { }

	public bool get_HasIdentifierValue() { }

	public bool get_HasNegativeIntValue() { }

	public bool get_HasPositiveIntValue() { }

	public bool get_HasStringValue() { }

	public string get_IdentifierValue() { }

	public RepeatedField<NamePart> get_Name() { }

	public long get_NegativeIntValue() { }

	public static MessageParser<UninterpretedOption> get_Parser() { }

	public ulong get_PositiveIntValue() { }

	public ByteString get_StringValue() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(UninterpretedOption other) { }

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

	public void set_AggregateValue(string value) { }

	public void set_DoubleValue(double value) { }

	public void set_IdentifierValue(string value) { }

	public void set_NegativeIntValue(long value) { }

	public void set_PositiveIntValue(ulong value) { }

	public void set_StringValue(ByteString value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

