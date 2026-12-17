namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class ValidatePurchaseFacebookInstantRequest : IMessage<ValidatePurchaseFacebookInstantRequest>, IMessage, IEquatable<ValidatePurchaseFacebookInstantRequest>, IDeepCloneable<ValidatePurchaseFacebookInstantRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ValidatePurchaseFacebookInstantRequest <.cctor>b__33_0() { }

	}

	private static readonly MessageParser<ValidatePurchaseFacebookInstantRequest> _parser; //Field offset: 0x0
	public const int SignedRequestFieldNumber = 1; //Field offset: 0x0
	public const int PersistFieldNumber = 2; //Field offset: 0x0
	private static readonly FieldCodec<Nullable`1<Boolean>> _single_persist_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string signedRequest_; //Field offset: 0x18
	private Nullable<Boolean> persist_; //Field offset: 0x20

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 260
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ValidatePurchaseFacebookInstantRequest> Parser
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
	public Nullable<Boolean> Persist
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string SignedRequest
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	private static ValidatePurchaseFacebookInstantRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ValidatePurchaseFacebookInstantRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ValidatePurchaseFacebookInstantRequest(ValidatePurchaseFacebookInstantRequest other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override ValidatePurchaseFacebookInstantRequest Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(ValidatePurchaseFacebookInstantRequest other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<ValidatePurchaseFacebookInstantRequest> get_Parser() { }

	public Nullable<Boolean> get_Persist() { }

	public string get_SignedRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(ValidatePurchaseFacebookInstantRequest other) { }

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

	public void set_Persist(Nullable<Boolean> value) { }

	public void set_SignedRequest(string value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

