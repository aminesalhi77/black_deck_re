namespace BlackDeck;

public interface IDataEventAvatarChanged : IDataEventBase, IEventBase
{
	int AvatarIndex { get; }
}
