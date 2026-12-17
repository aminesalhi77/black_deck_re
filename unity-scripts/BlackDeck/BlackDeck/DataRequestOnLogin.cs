using Newtonsoft.Json;

namespace BlackDeck;

public sealed class DataRequestOnLogin : BaseRequest<DataRequestOnLogin, DataResultOnLogin>
{
	public ConfigEnums.LoginSourceType SourceType;

	public IAuthProvider Provider;

	public bool Created;

	[JsonConstructor]
	public DataRequestOnLogin()
	{
	}

	public DataRequestOnLogin(ConfigEnums.LoginSourceType sourceType, IAuthProvider provider, bool created)
	{
	}
}
