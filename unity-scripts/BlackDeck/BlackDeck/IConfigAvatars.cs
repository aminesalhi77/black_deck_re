using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigAvatars
{
	IReadOnlyList<IAvatarGroup> AvatarGroups { get; }
}
