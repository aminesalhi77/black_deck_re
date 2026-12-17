namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "DEV_ConfigMailLauncher", menuName = "ScriptableObject/Mail/DEV_ConfigMailLauncher", order = 108)]
[Nullable(0)]
[NullableContext(1)]
public class DevConfigMailLauncher : BaseConfig
{
	public MailConfig MailConfig; //Field offset: 0x18
	public List<String> Versions; //Field offset: 0x20

	public DevConfigMailLauncher() { }

	public bool IsMailConfigValid() { }

}

