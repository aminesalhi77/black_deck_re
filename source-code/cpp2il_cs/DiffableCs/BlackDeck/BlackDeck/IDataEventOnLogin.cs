namespace BlackDeck;

public interface IDataEventOnLogin : IDataEventBase, IEventBase
{

	public bool FirstTime
	{
		 get { } //Length: 0
	}

	[Nullable(1)]
	public IAuthProvider Provider
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	public LoginSourceType SourceType
	{
		 get { } //Length: 0
	}

	public bool get_FirstTime() { }

	[NullableContext(1)]
	public IAuthProvider get_Provider() { }

	public LoginSourceType get_SourceType() { }

}

