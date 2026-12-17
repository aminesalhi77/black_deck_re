namespace BlackDeck;

[NullableContext(1)]
public interface IModuleConfigCreator
{

	public IAbilitiesTargetTags AbilitiesTargetTags(List<String> tags) { }

	public ITowerCardID TowerCardID(string cardId, int level, int cagedLevel) { }

}

