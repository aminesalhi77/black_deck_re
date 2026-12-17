namespace Google.Protobuf.Reflection;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class FeatureSetDefaults : IMessage<FeatureSetDefaults>, IMessage, IEquatable<FeatureSetDefaults>, IDeepCloneable<FeatureSetDefaults>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal FeatureSetDefaults <.cctor>b__47_0() { }

	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	internal static class Types
	{
		[DebuggerDisplay("{ToString(),nq}")]
		internal sealed class FeatureSetEditionDefault : IMessage<FeatureSetEditionDefault>, IMessage, IEquatable<FeatureSetEditionDefault>, IDeepCloneable<FeatureSetEditionDefault>, IBufferMessage
		{
			[CompilerGenerated]
			private sealed class <>c
			{
				public static readonly <>c <>9; //Field offset: 0x0

				private static <>c() { }

				public <>c() { }

				internal FeatureSetEditionDefault <.cctor>b__42_0() { }

			}

			private static readonly MessageParser<FeatureSetEditionDefault> _parser; //Field offset: 0x0
			private static readonly Edition EditionDefaultValue; //Field offset: 0x8
			private UnknownFieldSet _unknownFields; //Field offset: 0x10
			private int _hasBits0; //Field offset: 0x18
			private Edition edition_; //Field offset: 0x1C
			private FeatureSet overridableFeatures_; //Field offset: 0x20
			private FeatureSet fixedFeatures_; //Field offset: 0x28

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor
			{
				 get { } //Length: 204
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Edition Edition
			{
				 get { } //Length: 112
				 set { } //Length: 16
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FeatureSet FixedFeatures
			{
				 get { } //Length: 8
				 set { } //Length: 8
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasEdition
			{
				 get { } //Length: 12
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FeatureSet OverridableFeatures
			{
				 get { } //Length: 8
				 set { } //Length: 8
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<FeatureSetEditionDefault> Parser
			{
				 get { } //Length: 88
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
			{
				private get { } //Length: 76
			}

			private static FeatureSetEditionDefault() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FeatureSetEditionDefault() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FeatureSetEditionDefault(FeatureSetEditionDefault other) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int CalculateSize() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearEdition() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override FeatureSetEditionDefault Clone() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(FeatureSetEditionDefault other) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public virtual bool Equals(object other) { }

			public static MessageDescriptor get_Descriptor() { }

			public Edition get_Edition() { }

			public FeatureSet get_FixedFeatures() { }

			public bool get_HasEdition() { }

			public FeatureSet get_OverridableFeatures() { }

			public static MessageParser<FeatureSetEditionDefault> get_Parser() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public virtual int GetHashCode() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override void MergeFrom(FeatureSetEditionDefault other) { }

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

			public void set_Edition(Edition value) { }

			public void set_FixedFeatures(FeatureSet value) { }

			public void set_OverridableFeatures(FeatureSet value) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public virtual string ToString() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override void WriteTo(CodedOutputStream output) { }

		}


	}

	private static readonly MessageParser<FeatureSetDefaults> _parser; //Field offset: 0x0
	private static readonly FieldCodec<FeatureSetEditionDefault> _repeated_defaults_codec; //Field offset: 0x8
	private static readonly Edition MinimumEditionDefaultValue; //Field offset: 0x10
	private static readonly Edition MaximumEditionDefaultValue; //Field offset: 0x14
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private int _hasBits0; //Field offset: 0x18
	private readonly RepeatedField<FeatureSetEditionDefault> defaults_; //Field offset: 0x20
	private Edition minimumEdition_; //Field offset: 0x28
	private Edition maximumEdition_; //Field offset: 0x2C

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FeatureSetEditionDefault> Defaults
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
	public bool HasMaximumEdition
	{
		 get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMinimumEdition
	{
		 get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Edition MaximumEdition
	{
		 get { } //Length: 112
		 set { } //Length: 20
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Edition MinimumEdition
	{
		 get { } //Length: 112
		 set { } //Length: 20
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FeatureSetDefaults> Parser
	{
		 get { } //Length: 88
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 76
	}

	private static FeatureSetDefaults() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FeatureSetDefaults() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FeatureSetDefaults(FeatureSetDefaults other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMaximumEdition() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMinimumEdition() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override FeatureSetDefaults Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(FeatureSetDefaults other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	public RepeatedField<FeatureSetEditionDefault> get_Defaults() { }

	public static MessageDescriptor get_Descriptor() { }

	public bool get_HasMaximumEdition() { }

	public bool get_HasMinimumEdition() { }

	public Edition get_MaximumEdition() { }

	public Edition get_MinimumEdition() { }

	public static MessageParser<FeatureSetDefaults> get_Parser() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(FeatureSetDefaults other) { }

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

	public void set_MaximumEdition(Edition value) { }

	public void set_MinimumEdition(Edition value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

