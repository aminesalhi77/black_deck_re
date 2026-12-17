namespace BlackDeck;

public interface IDataEventAvatarChanged : IDataEventBase, IEventBase
{

	public int AvatarIndex
	{
		 get { } //Length: 0
	}

	public int get_AvatarIndex() { }

}

