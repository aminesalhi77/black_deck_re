namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "SetEquipmentConfigs", menuName = "ScriptableObject/Equipment/SetEquipmentConfigs", order = 101)]
[Nullable(0)]
[NullableContext(1)]
public class SetEquipmentConfigs : BaseConfig, IConfigsSetEquipment
{
	private Dictionary<String, IConfigSetEquipment> _setsCache; //Field offset: 0x18
	[SerializeField]
	private List<SetEquipmentConfig> setEquipmentConfigs; //Field offset: 0x20

	private override IReadOnlyList<IConfigSetEquipment> BlackDeck.IConfigsSetEquipment.SetEquipmentConfigs
	{
		private get { } //Length: 8
	}

	public SetEquipmentConfigs() { }

	private override IReadOnlyList<IConfigSetEquipment> BlackDeck.IConfigsSetEquipment.get_SetEquipmentConfigs() { }

	public override IConfigSetEquipment Get(string setId) { }

}

