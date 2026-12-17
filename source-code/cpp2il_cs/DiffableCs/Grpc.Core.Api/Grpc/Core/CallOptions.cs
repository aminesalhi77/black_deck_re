namespace Grpc.Core;

[Nullable(0)]
[NullableContext(2)]
public struct CallOptions
{
	private Metadata headers; //Field offset: 0x0
	private Nullable<DateTime> deadline; //Field offset: 0x8
	private CancellationToken cancellationToken; //Field offset: 0x18
	private WriteOptions writeOptions; //Field offset: 0x20
	private ContextPropagationToken propagationToken; //Field offset: 0x28
	private CallCredentials credentials; //Field offset: 0x30
	private CallFlags flags; //Field offset: 0x38

	public CancellationToken CancellationToken
	{
		 get { } //Length: 8
	}

	public CallCredentials Credentials
	{
		 get { } //Length: 8
	}

	public Nullable<DateTime> Deadline
	{
		 get { } //Length: 12
	}

	public Metadata Headers
	{
		 get { } //Length: 8
	}

	public WriteOptions WriteOptions
	{
		 get { } //Length: 8
	}

	public CallOptions(Metadata headers = null, Nullable<DateTime> deadline = null, CancellationToken cancellationToken = null, WriteOptions writeOptions = null, ContextPropagationToken propagationToken = null, CallCredentials credentials = null) { }

	public CancellationToken get_CancellationToken() { }

	public CallCredentials get_Credentials() { }

	public Nullable<DateTime> get_Deadline() { }

	public Metadata get_Headers() { }

	public WriteOptions get_WriteOptions() { }

}

