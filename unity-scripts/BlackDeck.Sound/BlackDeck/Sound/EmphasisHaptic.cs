using UnityEngine;

namespace BlackDeck.Sound;

[CreateAssetMenu(fileName = "EmphasisHaptic", menuName = "ScriptableObject/Haptics/EmphasisHaptic")]
public class EmphasisHaptic : HapticConfig
{
	public float Amplitude;

	public float Frequency;
}
