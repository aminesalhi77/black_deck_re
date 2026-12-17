using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace BlackDeck.Sound;

public class SoundManager : MonoBehaviour, ISound, IModuleFixedUpdate, IModule, IModuleInitialize
{
	[Header("Config")]
	[SerializeField]
	private SoundConfig config;

	[SerializeField]
	private HapticCollection hapticCollection;

	[SerializeField]
	[Header("Objects")]
	private AudioSource music;

	[SerializeField]
	private GameObject sound;

	private readonly Dictionary<string, AudioClip> _audioClips;

	private readonly List<IAudioData> _spamSound;

	private IConfigSound _configSound;

	private Tween _musicTween;

	private bool _hapticOn;

	public bool GetMusicOn { get; private set; }

	public bool GetSoundOn { get; private set; }

	public bool GetHapticOn
	{
		get
		{
			return false;
		}
		private set
		{
		}
	}

	public int Order => 0;

	HapticCollection ISound.HapticCollection => null;

	public void OnInitialize()
	{
	}

	public void OnDestroy()
	{
	}

	private void Load()
	{
	}

	private void Save()
	{
	}

	public void PlayMusic(ConfigEnums.SoundName name, bool looped)
	{
	}

	public void MusicOff()
	{
	}

	public void MusicOn()
	{
	}

	public AudioSource PlaySounds(ConfigEnums.SoundName name, float volume = 1f, float pitch = 1f)
	{
		return null;
	}

	public void HideSound(AudioSource audioSource)
	{
	}

	public void SoundOff()
	{
	}

	public void SoundOn()
	{
	}

	public void OnFixedUpdate(float deltaTime)
	{
	}

	void ISound.PlayHaptic(HapticConfig config)
	{
	}

	public void HapticOff()
	{
	}

	public void HapticOn()
	{
	}

	public bool IsHapticSupported()
	{
		return false;
	}
}
