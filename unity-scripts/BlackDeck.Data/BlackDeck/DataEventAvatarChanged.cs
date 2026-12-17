namespace BlackDeck;

public class DataEventAvatarChanged : IDataEventAvatarChanged, IDataEventBase, IEventBase
{
	public int AvatarIndex { get; set; }
}
