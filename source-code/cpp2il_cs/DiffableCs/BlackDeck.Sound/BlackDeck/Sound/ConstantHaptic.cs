namespace BlackDeck.Sound;

[CreateAssetMenu(fileName = "ConstantHaptic", menuName = "ScriptableObject/Haptics/ConstantHaptic")]
public class ConstantHaptic : HapticConfig
{
	public float Amplitude; //Field offset: 0x18
	public float Frequency; //Field offset: 0x1C
	public float Duration; //Field offset: 0x20

	public ConstantHaptic() { }

}

