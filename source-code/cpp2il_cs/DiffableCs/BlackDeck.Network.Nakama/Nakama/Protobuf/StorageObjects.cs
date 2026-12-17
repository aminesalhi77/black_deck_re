namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class StorageObjects : IMessage<StorageObjects>, IMessage, IEquatable<StorageObjects>, IDeepCloneable<StorageObjects>, IBufferMessage, IApiStorageObjects
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal StorageObjects <.cctor>b__29_0() { }

	}

	private static readonly MessageParser<StorageObjects> _parser; //Field offset: 0x0
	public const int ObjectsFieldNumber = 1; //Field offset: 0x0
	private static readonly FieldCodec<StorageObject> _repeated_objects_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<StorageObject> objects_; //Field offset: 0x18

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 260
	}

	[Nullable(1)]
	private override IEnumerable<IApiStorageObject> Nakama.IApiStorageObjects.Objects
	{
		[NullableContext(1)]
		private get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<StorageObject> Objects
	{
		 get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<StorageObjects> Parser
	{
		 get { } //Length: 88
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 76
	}

	private static StorageObjects() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StorageObjects() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StorageObjects(StorageObjects other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override StorageObjects Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(StorageObjects other) { }

	public static MessageDescriptor get_Descriptor() { }

	public RepeatedField<StorageObject> get_Objects() { }

	public static MessageParser<StorageObjects> get_Parser() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(StorageObjects other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(CodedInputStream input) { }

	[NullableContext(1)]
	private override IEnumerable<IApiStorageObject> Nakama.IApiStorageObjects.get_Objects() { }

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

