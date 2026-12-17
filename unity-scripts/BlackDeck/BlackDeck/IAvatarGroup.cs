using System.Collections.Generic;

namespace BlackDeck;

public interface IAvatarGroup
{
	AvatarGroupType GroupType { get; }

	string GroupName { get; }

	IReadOnlyList<IAvatarConfig> AvatarConfigs { get; }

	IReadOnlyList<int> AvatarIds { get; }
}
