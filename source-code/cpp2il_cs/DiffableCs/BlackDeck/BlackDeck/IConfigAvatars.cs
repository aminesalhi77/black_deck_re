namespace BlackDeck;

[NullableContext(1)]
public interface IConfigAvatars
{

	public IReadOnlyList<IAvatarGroup> AvatarGroups
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IAvatarGroup> get_AvatarGroups() { }

}

