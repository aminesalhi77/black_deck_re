namespace BlackDeck;

public interface IDataEventOnLogin : IDataEventBase, IEventBase
{
	ConfigEnums.LoginSourceType SourceType { get; }

	IAuthProvider Provider { get; }

	bool FirstTime { get; }
}
