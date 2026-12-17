using UnityEngine;

namespace BlackDeck;

public interface IBattleWindowAsset
{
	Sprite FireTexture { get; }

	Sprite FrostTexture { get; }

	Sprite LightningTexture { get; }

	Sprite PoisonTexture { get; }

	Sprite GroundTexture { get; }

	Sprite ElementShieldTexture { get; }
}
