namespace Grpc.Net.Client.Internal;

[Nullable(0)]
[NullableContext(1)]
internal abstract class GrpcCall
{
	[Nullable(0)]
	private sealed class ActivityStartData
	{
		[CompilerGenerated]
		private readonly HttpRequestMessage <Request>k__BackingField; //Field offset: 0x10

		public HttpRequestMessage Request
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		internal ActivityStartData(HttpRequestMessage request) { }

		[CompilerGenerated]
		public HttpRequestMessage get_Request() { }

		public virtual string ToString() { }

	}

	[Nullable(0)]
	private sealed class ActivityStopData
	{
		[CompilerGenerated]
		[Nullable(2)]
		private readonly HttpResponseMessage <Response>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly HttpRequestMessage <Request>k__BackingField; //Field offset: 0x18

		public HttpRequestMessage Request
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		[Nullable(2)]
		public HttpResponseMessage Response
		{
			[CompilerGenerated]
			[NullableContext(2)]
			 get { } //Length: 8
		}

		internal ActivityStopData(HttpResponseMessage response, HttpRequestMessage request) { }

		[CompilerGenerated]
		public HttpRequestMessage get_Request() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public HttpResponseMessage get_Response() { }

		public virtual string ToString() { }

	}

	[Nullable(2)]
	private GrpcCallSerializationContext _serializationContext; //Field offset: 0x10
	[Nullable(2)]
	private DefaultDeserializationContext _deserializationContext; //Field offset: 0x18
	[CompilerGenerated]
	[Nullable(2)]
	private Metadata <Trailers>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <ResponseFinished>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[Nullable(2)]
	private HttpResponseMessage <HttpResponse>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly CallOptions <Options>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly ILogger <Logger>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly GrpcChannel <Channel>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[Nullable(2)]
	private string <RequestGrpcEncoding>k__BackingField; //Field offset: 0x88

	public abstract Task<Status> CallTask
	{
		 get { } //Length: 0
	}

	public abstract CancellationToken CancellationToken
	{
		 get { } //Length: 0
	}

	public GrpcChannel Channel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DefaultDeserializationContext DeserializationContext
	{
		 get { } //Length: 112
	}

	[Nullable(2)]
	public HttpResponseMessage HttpResponse
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 8
	}

	public ILogger Logger
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CallOptions Options
	{
		[CompilerGenerated]
		 get { } //Length: 28
	}

	[Nullable(2)]
	public internal string RequestGrpcEncoding
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		internal set { } //Length: 8
	}

	public abstract Type RequestType
	{
		 get { } //Length: 0
	}

	public override bool ResponseFinished
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public GrpcCallSerializationContext SerializationContext
	{
		 get { } //Length: 132
	}

	[Nullable(2)]
	protected Metadata Trailers
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 8
	}

	protected GrpcCall(CallOptions options, GrpcChannel channel) { }

	public override Exception CreateFailureStatusException(Status status) { }

	internal RpcException CreateRpcException(Status status) { }

	public abstract Task<Status> get_CallTask() { }

	public abstract CancellationToken get_CancellationToken() { }

	[CompilerGenerated]
	public GrpcChannel get_Channel() { }

	public DefaultDeserializationContext get_DeserializationContext() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public HttpResponseMessage get_HttpResponse() { }

	[CompilerGenerated]
	public ILogger get_Logger() { }

	[CompilerGenerated]
	public CallOptions get_Options() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_RequestGrpcEncoding() { }

	public abstract Type get_RequestType() { }

	[CompilerGenerated]
	public override bool get_ResponseFinished() { }

	public GrpcCallSerializationContext get_SerializationContext() { }

	[CompilerGenerated]
	[NullableContext(2)]
	protected Metadata get_Trailers() { }

	public CancellationToken GetCanceledToken(CancellationToken methodCancellationToken) { }

	private static StatusCode MapHttpStatusToGrpcCode(HttpStatusCode httpStatusCode) { }

	[CompilerGenerated]
	[NullableContext(2)]
	protected void set_HttpResponse(HttpResponseMessage value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal void set_RequestGrpcEncoding(string value) { }

	[CompilerGenerated]
	protected void set_ResponseFinished(bool value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	protected void set_Trailers(Metadata value) { }

	[NullableContext(2)]
	protected bool TryGetTrailers(out Metadata trailers) { }

	internal static Nullable<Status> ValidateHeaders(HttpResponseMessage httpResponse, out Metadata trailers) { }

}

