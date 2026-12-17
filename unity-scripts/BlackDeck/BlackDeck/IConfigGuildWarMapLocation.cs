using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigGuildWarMapLocation
{
	ConfigEnums.GuildWarPosition Position { get; }

	int CaptureBonus { get; }

	int DefenseSlots { get; }

	bool IsGods { get; }

	IReadOnlyList<IReadOnlyList<ConfigEnums.GuildWarPosition>> Prerequisites { get; }
}
