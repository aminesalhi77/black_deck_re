using System;

namespace BlackDeck;

[Serializable]
public class NetworkParametersLogAuth : NetworkParametersBase
{
	public ConfigEnums.LoginProviderType ProviderType;

	public string Token;

	public string AccountFrom;

	public string AccountTo;
}
