using System.Collections.Generic;

namespace BlackDeck.Features;

public class FeatureTutorialStep : FeatureTutorialBase<IConfigTutorialStep>, IFeatureTutorialStep
{
	private static readonly ILogger Logger;

	public bool LogicOnly => false;

	public FeatureTutorialStep(IConfigTutorialStep configStep, bool isComplete)
		: base((IConfigTutorialStep)null, false)
	{
	}

	public override bool CanRun(TutorialPlace place, TutorialPhase phase, int turn, int battleStage, int rank, int lastStage, string claimedMission, bool isBanned, IEnumerable<IDataModelMission> notClaimedMissions, IEnumerable<IDataModelMission> notCompleteMissions, IReadOnlyList<IDeckCard> playerCards)
	{
		return false;
	}

	public override string ToString()
	{
		return null;
	}
}
