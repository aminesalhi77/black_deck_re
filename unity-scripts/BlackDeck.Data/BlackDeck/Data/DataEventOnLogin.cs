namespace BlackDeck.Data;

public class DataEventOnLogin : IDataEventOnLogin, IDataEventBase, IEventBase
{
	public ConfigEnums.LoginSourceType SourceType { get; }

	public IAuthProvider Provider { get; }

	public bool FirstTime { get; }

	public DataEventOnLogin(ConfigEnums.LoginSourceType sourceType, IAuthProvider provider, bool firstTime)
	{
	}
}
