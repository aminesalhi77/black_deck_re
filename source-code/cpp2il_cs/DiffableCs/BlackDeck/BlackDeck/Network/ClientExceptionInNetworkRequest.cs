namespace BlackDeck.Network;

[Nullable(0)]
[NullableContext(1)]
public class ClientExceptionInNetworkRequest : NetworkError
{
	[CompilerGenerated]
	private Exception <Exception>k__BackingField; //Field offset: 0x28

	public private Exception Exception
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public ClientExceptionInNetworkRequest(Exception ex, string addDescription) { }

	[CompilerGenerated]
	public Exception get_Exception() { }

	[CompilerGenerated]
	private void set_Exception(Exception value) { }

}

