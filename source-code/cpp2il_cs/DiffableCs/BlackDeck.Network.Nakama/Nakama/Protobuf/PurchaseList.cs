namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class PurchaseList : IMessage<PurchaseList>, IMessage, IEquatable<PurchaseList>, IDeepCloneable<PurchaseList>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal PurchaseList <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<PurchaseList> _parser; //Field offset: 0x0
	public const int ValidatedPurchasesFieldNumber = 1; //Field offset: 0x0
	public const int CursorFieldNumber = 2; //Field offset: 0x0
	public const int PrevCursorFieldNumber = 3; //Field offset: 0x0
	private static readonly FieldCodec<ValidatedPurchase> _repeated_validatedPurchases_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<ValidatedPurchase> validatedPurchases_; //Field offset: 0x18
	private string cursor_; //Field offset: 0x20
	private string prevCursor_; //Field offset: 0x28

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Cursor
	{
		 get { } //Length: 8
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
	public static MessageParser<PurchaseList> Parser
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
	public string PrevCursor
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ValidatedPurchase> ValidatedPurchases
	{
		 get { } //Length: 8
	}

	private static PurchaseList() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PurchaseList() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PurchaseList(PurchaseList other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override PurchaseList Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(PurchaseList other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	public string get_Cursor() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<PurchaseList> get_Parser() { }

	public string get_PrevCursor() { }

	public RepeatedField<ValidatedPurchase> get_ValidatedPurchases() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(PurchaseList other) { }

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

	public void set_Cursor(string value) { }

	public void set_PrevCursor(string value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

