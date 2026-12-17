namespace BlackDeck.Network;

public class PermissionDeniedError : NetworkError
{
	[CompilerGenerated]
	private readonly int <GrpcStatusCode>k__BackingField; //Field offset: 0x28

	public int GrpcStatusCode
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[NullableContext(1)]
	public PermissionDeniedError(string description, int grpcStatusCode) { }

	[CompilerGenerated]
	public int get_GrpcStatusCode() { }

}

