using System;
using System.Collections.Generic;

namespace BlackDeck.Features;

public class FeatureTutorialCustom : FeatureBase, IFeatureTutorialCustom, IFeature
{
	private readonly Dictionary<TutorialStepCustomCondition, ITutorialCustomCondition> _customConditions;

	private readonly Dictionary<Type, ITutorialCustomLogic> _customLogics;

	public override void OnInitialized()
	{
	}

	private void InitConditions()
	{
	}

	private void InitLogics()
	{
	}

	public bool CheckCondition(TutorialStepCustomCondition condition)
	{
		return false;
	}

	public void StartStep(IConfigTutorialCustomLogic? logicConfig)
	{
	}

	public void CompleteStep(IConfigTutorialCustomLogic? logicConfig)
	{
	}
}
