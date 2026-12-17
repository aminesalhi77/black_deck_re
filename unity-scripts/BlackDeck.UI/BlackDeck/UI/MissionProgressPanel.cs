using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class MissionProgressPanel : MilestonesProgressPanel<MissionMilestonePoint>
{
	[Space]
	[SerializeField]
	protected TMP_Text captionText;

	[SerializeField]
	protected TMP_Text counterText;

	protected override string ElementPoolTag => null;

	public override void Setup(IEnumerable<IDataModelMission> milestones)
	{
	}
}
