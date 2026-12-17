using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
internal class CampaignStages : ICampaignStages
{
	[SerializeField]
	private List<CampaignStage> stages;

	public IReadOnlyList<IConfigCampaignStage> GetStages => null;

	public CampaignStages(List<CampaignStage> stages)
	{
	}
}
