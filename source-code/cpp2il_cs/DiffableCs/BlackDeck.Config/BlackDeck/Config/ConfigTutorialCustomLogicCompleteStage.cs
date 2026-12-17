namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "CustomLogic_CompleteStage", menuName = "ScriptableObject/Tutorial/CustomLogic/CompleteStage")]
[Nullable(0)]
[NullableContext(1)]
public class ConfigTutorialCustomLogicCompleteStage : ConfigTutorialCustomLogicBase
{
	[SerializeField]
	private string stageId; //Field offset: 0x18

	public string StageId
	{
		 get { } //Length: 8
	}

	public ConfigTutorialCustomLogicCompleteStage() { }

	public string get_StageId() { }

}

