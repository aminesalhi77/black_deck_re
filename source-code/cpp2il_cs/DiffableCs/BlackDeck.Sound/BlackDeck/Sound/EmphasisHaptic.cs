namespace BlackDeck.Sound;

[CreateAssetMenu(fileName = "EmphasisHaptic", menuName = "ScriptableObject/Haptics/EmphasisHaptic")]
public class EmphasisHaptic : HapticConfig
{
	public float Amplitude; //Field offset: 0x18
	public float Frequency; //Field offset: 0x1C

	public EmphasisHaptic() { }

}

