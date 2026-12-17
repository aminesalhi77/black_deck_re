using System;

namespace BlackDeck.Features;

public abstract class TutorialCustomLogicBase<T> : ITutorialCustomLogic where T : notnull, IConfigTutorialCustomLogic
{
	public Type ConfigType => null;

	public virtual void StartStep(T config)
	{
	}

	public virtual void CompleteStep(T config)
	{
	}

	void ITutorialCustomLogic.StartStep(IConfigTutorialCustomLogic config)
	{
	}

	void ITutorialCustomLogic.CompleteStep(IConfigTutorialCustomLogic config)
	{
	}
}
