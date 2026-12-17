using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck;

public interface IBuildContext
{
	IEnumerable<string> AllLocalSprites { get; }

	IEnumerable<string> AllRemoteSprites { get; }

	IReadOnlyList<ScriptableObject> AllConfigs { get; }

	bool IsSpriteExist(string spriteName);

	bool IsRemoteSpriteExist(string spriteName);

	bool IsLocalSpriteExist(string spriteName);
}
