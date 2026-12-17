namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "CustomLogic_ReceiveResources", menuName = "ScriptableObject/Tutorial/CustomLogic/ReceiveResources")]
[Nullable(0)]
[NullableContext(1)]
public class ConfigTutorialCustomLogicReceiveResources : ConfigTutorialCustomLogicBase
{
	[SerializeField]
	private List<ResourceCount> resources; //Field offset: 0x18

	public List<ResourceCount> Resources
	{
		 get { } //Length: 8
	}

	public ConfigTutorialCustomLogicReceiveResources() { }

	public List<ResourceCount> get_Resources() { }

}

