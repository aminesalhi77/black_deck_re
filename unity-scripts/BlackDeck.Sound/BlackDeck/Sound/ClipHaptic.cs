using Lofelt.NiceVibrations;
using UnityEngine;

namespace BlackDeck.Sound;

[CreateAssetMenu(fileName = "ClipHaptic", menuName = "ScriptableObject/Haptics/ClipHaptic")]
public class ClipHaptic : HapticConfig
{
	public HapticClip Clip;
}
