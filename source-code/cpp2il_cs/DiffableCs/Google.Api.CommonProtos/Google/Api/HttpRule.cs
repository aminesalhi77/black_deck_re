namespace Google.Api;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class HttpRule : IMessage<HttpRule>, IMessage, IEquatable<HttpRule>, IDeepCloneable<HttpRule>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal HttpRule <.cctor>b__87_0() { }

	}

	internal enum PatternOneofCase
	{
		None = 0,
		Get = 2,
		Put = 3,
		Post = 4,
		Delete = 5,
		Patch = 6,
		Custom = 8,
	}

	private static readonly MessageParser<HttpRule> _parser; //Field offset: 0x0
	private static readonly FieldCodec<HttpRule> _repeated_additionalBindings_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string selector_; //Field offset: 0x18
	private string body_; //Field offset: 0x20
	private string responseBody_; //Field offset: 0x28
	private readonly RepeatedField<HttpRule> additionalBindings_; //Field offset: 0x30
	private object pattern_; //Field offset: 0x38
	private PatternOneofCase patternCase_; //Field offset: 0x40

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<HttpRule> AdditionalBindings
	{
		 get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Body
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CustomHttpPattern Custom
	{
		 get { } //Length: 108
		 set { } //Length: 52
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Delete
	{
		 get { } //Length: 128
		 set { } //Length: 136
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 260
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Get
	{
		 get { } //Length: 128
		 set { } //Length: 136
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDelete
	{
		 get { } //Length: 16
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasGet
	{
		 get { } //Length: 16
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPatch
	{
		 get { } //Length: 16
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPost
	{
		 get { } //Length: 16
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPut
	{
		 get { } //Length: 16
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HttpRule> Parser
	{
		 get { } //Length: 88
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Patch
	{
		 get { } //Length: 128
		 set { } //Length: 136
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PatternOneofCase PatternCase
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
	public string Post
	{
		 get { } //Length: 128
		 set { } //Length: 136
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Put
	{
		 get { } //Length: 128
		 set { } //Length: 136
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ResponseBody
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Selector
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	private static HttpRule() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HttpRule(HttpRule other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HttpRule() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDelete() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearGet() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPatch() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPattern() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPost() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPut() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override HttpRule Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(HttpRule other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	public RepeatedField<HttpRule> get_AdditionalBindings() { }

	public string get_Body() { }

	public CustomHttpPattern get_Custom() { }

	public string get_Delete() { }

	public static MessageDescriptor get_Descriptor() { }

	public string get_Get() { }

	public bool get_HasDelete() { }

	public bool get_HasGet() { }

	public bool get_HasPatch() { }

	public bool get_HasPost() { }

	public bool get_HasPut() { }

	public static MessageParser<HttpRule> get_Parser() { }

	public string get_Patch() { }

	public PatternOneofCase get_PatternCase() { }

	public string get_Post() { }

	public string get_Put() { }

	public string get_ResponseBody() { }

	public string get_Selector() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(HttpRule other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Body(string value) { }

	public void set_Custom(CustomHttpPattern value) { }

	public void set_Delete(string value) { }

	public void set_Get(string value) { }

	public void set_Patch(string value) { }

	public void set_Post(string value) { }

	public void set_Put(string value) { }

	public void set_ResponseBody(string value) { }

	public void set_Selector(string value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

