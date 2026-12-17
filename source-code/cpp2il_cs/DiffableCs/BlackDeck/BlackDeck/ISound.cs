namespace BlackDeck;

[NullableContext(1)]
public interface ISound : IModuleFixedUpdate, IModule
{

	public bool GetHapticOn
	{
		 get { } //Length: 0
	}

	public bool GetMusicOn
	{
		 get { } //Length: 0
	}

	public bool GetSoundOn
	{
		 get { } //Length: 0
	}

	public HapticCollection HapticCollection
	{
		 get { } //Length: 0
	}

	public bool get_GetHapticOn() { }

	public bool get_GetMusicOn() { }

	public bool get_GetSoundOn() { }

	public HapticCollection get_HapticCollection() { }

	public void HapticOff() { }

	public void HapticOn() { }

	public void HideSound(AudioSource audioSource) { }

	public bool IsHapticSupported() { }

	public void MusicOff() { }

	public void MusicOn() { }

	public void PlayHaptic(HapticConfig clip) { }

	public void PlayMusic(SoundName name, bool looped) { }

	public AudioSource PlaySounds(SoundName name, float volume = 1, float pitch = 1) { }

	public void SoundOff() { }

	public void SoundOn() { }

}

