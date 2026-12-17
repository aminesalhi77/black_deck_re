using UnityEngine;

namespace BlackDeck;

public interface IConfigTrophyRoad
{
	Color BackgroundColor { get; }

	Color MainColor { get; }

	Color ExtraColor1 { get; }

	Color ExtraColor2 { get; }

	Color HubPanelColor { get; }

	Color HubPatternColor { get; }

	Color HubLightColor { get; }

	Color HubParticleColor { get; }

	string ProgressSoftCurrencyId { get; }

	int HoursToCollectRewards { get; }

	ILootPackage BonusLootConfig { get; }

	int[] SpecialRewards { get; }
}
