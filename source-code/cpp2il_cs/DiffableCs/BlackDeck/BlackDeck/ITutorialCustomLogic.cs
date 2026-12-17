namespace BlackDeck;

[NullableContext(1)]
public interface ITutorialCustomLogic
{

	public void CompleteStep(IConfigTutorialCustomLogic config) { }

	public void StartStep(IConfigTutorialCustomLogic config) { }

}

