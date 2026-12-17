namespace BlackDeck.Features;

public class FeatureTutorialCustom : FeatureBase, IFeatureTutorialCustom, IFeature
{
	[Nullable(1)]
	private readonly Dictionary<TutorialStepCustomCondition, ITutorialCustomCondition> _customConditions; //Field offset: 0x10
	[Nullable(1)]
	private readonly Dictionary<Type, ITutorialCustomLogic> _customLogics; //Field offset: 0x18

	public FeatureTutorialCustom() { }

	public override bool CheckCondition(TutorialStepCustomCondition condition) { }

	[NullableContext(2)]
	public override void CompleteStep(IConfigTutorialCustomLogic logicConfig) { }

	private void InitConditions() { }

	private void InitLogics() { }

	public virtual void OnInitialized() { }

	[NullableContext(2)]
	public override void StartStep(IConfigTutorialCustomLogic logicConfig) { }

}

