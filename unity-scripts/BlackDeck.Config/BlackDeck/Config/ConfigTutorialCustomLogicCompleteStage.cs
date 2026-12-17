using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "CustomLogic_CompleteStage", menuName = "ScriptableObject/Tutorial/CustomLogic/CompleteStage")]
public class ConfigTutorialCustomLogicCompleteStage : ConfigTutorialCustomLogicBase
{
	[SerializeField]
	private string stageId;

	public string StageId => null;
}
