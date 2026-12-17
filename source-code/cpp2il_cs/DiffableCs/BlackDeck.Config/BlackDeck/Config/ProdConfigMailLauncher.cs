namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "PROD_ConfigMailLauncher", menuName = "ScriptableObject/Mail/PROD_ConfigMailLauncher", order = 108)]
[Nullable(0)]
[NullableContext(1)]
public class ProdConfigMailLauncher : BaseConfig
{
	public MailConfig MailConfig; //Field offset: 0x18
	public List<String> Versions; //Field offset: 0x20

	public ProdConfigMailLauncher() { }

	public bool IsMailConfigValid() { }

}

