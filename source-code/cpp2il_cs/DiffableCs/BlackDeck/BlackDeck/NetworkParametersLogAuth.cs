namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkParametersLogAuth : NetworkParametersBase
{
	public LoginProviderType ProviderType; //Field offset: 0x88
	public string Token; //Field offset: 0x90
	public string AccountFrom; //Field offset: 0x98
	public string AccountTo; //Field offset: 0xA0

	public NetworkParametersLogAuth() { }

}

