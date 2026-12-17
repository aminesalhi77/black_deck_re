using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Sound;

[CreateAssetMenu(fileName = "SoundConfig", menuName = "ScriptableObject/Configs/SoundConfig", order = 0)]
internal class SoundConfig : ScriptableObject, IConfigSound, IAutoConfigurable
{
	[SerializeField]
	[Header("Sound Setting")]
	private float spamDelay;

	[SerializeField]
	[Space]
	private List<AudioClip> clipsList;

	public float SpamDelay => 0f;

	public IReadOnlyList<AudioClip> ClipsList => null;

	public void UpdateConfig(bool strict)
	{
	}
}
