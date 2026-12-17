using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "Stage", menuName = "ScriptableObject/Campaign/Stage", order = 41)]
public class CampaignStage : BaseConfig, IConfigCampaignStage
{
	[SerializeField]
	private int stageID;

	[SerializeField]
	private bool randomPosition;

	[SerializeField]
	private float powerDifferenceExponent;

	[SerializeField]
	private List<StageCardsConfig> stageCardsConfigs;

	[SerializeField]
	[Space]
	private int cardsForStars2;

	[SerializeField]
	private int cardsForStars3;

	public int StageID => 0;

	public bool RandomPosition => false;

	public float PowerDifferenceExponent => 0f;

	public IReadOnlyList<IStageCardsConfig> StageCards => null;

	public int CardsForStars2 => 0;

	public int CardsForStars3 => 0;
}
