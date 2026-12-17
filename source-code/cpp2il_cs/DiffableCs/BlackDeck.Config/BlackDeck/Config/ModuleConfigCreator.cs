namespace BlackDeck.Config;

internal class ModuleConfigCreator : IModuleConfigCreator
{

	public ModuleConfigCreator() { }

	[NullableContext(1)]
	public override IAbilitiesTargetTags AbilitiesTargetTags(List<String> tags) { }

	[NullableContext(1)]
	public override ITowerCardID TowerCardID(string cardId, int level, int cagedLevel) { }

}

