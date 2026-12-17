namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "STAGE_ConfigMailLauncher", menuName = "ScriptableObject/Mail/STAGE_ConfigMailLauncher", order = 109)]
[Nullable(0)]
[NullableContext(1)]
public class StageConfigMailLauncher : BaseConfig
{
	public MailConfig MailConfig; //Field offset: 0x18
	public List<String> Versions; //Field offset: 0x20

	public StageConfigMailLauncher() { }

	public bool IsMailConfigValid() { }

}

