using System.Collections.Generic;

namespace BlackDeck;

public interface IModuleConfigCreator
{
	ITowerCardID TowerCardID(string cardId, int level, int cagedLevel);

	IAbilitiesTargetTags AbilitiesTargetTags(List<string> tags);
}
