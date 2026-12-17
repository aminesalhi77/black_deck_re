using UnityEngine;

namespace BlackDeck.Sound;

[CreateAssetMenu(fileName = "ConstantHaptic", menuName = "ScriptableObject/Haptics/ConstantHaptic")]
public class ConstantHaptic : HapticConfig
{
	public float Amplitude;

	public float Frequency;

	public float Duration;
}
