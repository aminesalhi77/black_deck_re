using Lofelt.NiceVibrations;
using UnityEngine;

namespace BlackDeck.Sound;

[CreateAssetMenu(fileName = "PresetHaptic", menuName = "ScriptableObject/Haptics/PresetHaptic")]
public class PresetHaptic : HapticConfig
{
	public HapticPatterns.PresetType Preset;
}
