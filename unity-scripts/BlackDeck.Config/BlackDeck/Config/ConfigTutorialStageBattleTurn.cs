using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
internal sealed class ConfigTutorialStageBattleTurn : IConfigTutorialStageBattleTurn
{
	[SerializeField]
	internal int turn;

	[SerializeField]
	internal int slotSelected;

	[SerializeField]
	internal int slotAttacked;

	int IConfigTutorialStageBattleTurn.Turn => 0;

	int IConfigTutorialStageBattleTurn.SlotSelected => 0;

	int IConfigTutorialStageBattleTurn.SlotAttacked => 0;
}
