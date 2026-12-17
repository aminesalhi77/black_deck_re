using BlackDeck.Sound;
using UnityEngine;

namespace BlackDeck;

public interface ISound : IModuleFixedUpdate, IModule
{
	bool GetMusicOn { get; }

	bool GetSoundOn { get; }

	bool GetHapticOn { get; }

	HapticCollection HapticCollection { get; }

	void PlayMusic(ConfigEnums.SoundName name, bool looped);

	void MusicOff();

	void MusicOn();

	AudioSource PlaySounds(ConfigEnums.SoundName name, float volume = 1f, float pitch = 1f);

	void HideSound(AudioSource audioSource);

	void SoundOff();

	void SoundOn();

	void PlayHaptic(HapticConfig clip);

	void HapticOff();

	void HapticOn();

	bool IsHapticSupported();
}
