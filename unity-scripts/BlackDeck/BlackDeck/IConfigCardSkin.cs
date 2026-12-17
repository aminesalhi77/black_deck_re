using System;
using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigCardSkin
{
	string SkinId { get; }

	string CardId { get; }

	string SpriteId { get; }

	int AvatarId { get; }

	DateTime UnlockTime { get; }

	ConfigEnums.RarityType RarityType { get; }

	IReadOnlyList<IConfigCardSkinStatLevel> StatLevels { get; }
}
