using System.Collections.Generic;

namespace BlackDeck.Config;

internal class ModuleConfigCreator : IModuleConfigCreator
{
	public ITowerCardID TowerCardID(string cardId, int level, int cagedLevel)
	{
		return null;
	}

	public IAbilitiesTargetTags AbilitiesTargetTags(List<string> tags)
	{
		return null;
	}
}
