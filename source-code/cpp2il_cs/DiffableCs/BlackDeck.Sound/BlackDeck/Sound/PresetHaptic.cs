namespace BlackDeck.Sound;

[CreateAssetMenu(fileName = "PresetHaptic", menuName = "ScriptableObject/Haptics/PresetHaptic")]
public class PresetHaptic : HapticConfig
{
	public PresetType Preset; //Field offset: 0x18

	public PresetHaptic() { }

}

