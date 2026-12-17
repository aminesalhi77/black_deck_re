namespace Nakama;

public interface IChannel
{

	public string Id
	{
		 get { } //Length: 0
	}

	public IEnumerable<IUserPresence> Presences
	{
		 get { } //Length: 0
	}

	public string get_Id() { }

	public IEnumerable<IUserPresence> get_Presences() { }

}

