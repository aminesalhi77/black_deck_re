namespace BlackDeck.Sound;

[CreateAssetMenu(fileName = "ClipHaptic", menuName = "ScriptableObject/Haptics/ClipHaptic")]
public class ClipHaptic : HapticConfig
{
	[Nullable(1)]
	public HapticClip Clip; //Field offset: 0x18

	public ClipHaptic() { }

}

