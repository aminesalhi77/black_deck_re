namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public abstract class TutorialCustomLogicBase : ITutorialCustomLogic
{

	public Type ConfigType
	{
		 get { } //Length: 100
	}

	protected TutorialCustomLogicBase`1() { }

	private override void BlackDeck.ITutorialCustomLogic.CompleteStep(IConfigTutorialCustomLogic config) { }

	private override void BlackDeck.ITutorialCustomLogic.StartStep(IConfigTutorialCustomLogic config) { }

	public override void CompleteStep(T config) { }

	public Type get_ConfigType() { }

	public override void StartStep(T config) { }

}

