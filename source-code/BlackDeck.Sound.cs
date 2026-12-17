using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using DG.Tweening;
using Lofelt.NiceVibrations;
using UnityEngine;

[assembly: AssemblyVersion("0.0.0.0")]
namespace Microsoft.CodeAnalysis
{
	internal sealed class EmbeddedAttribute : Attribute
	{
		public EmbeddedAttribute()
		{
			throw null;
		}
	}
}
namespace System.Runtime.CompilerServices
{
	internal sealed class NullableAttribute : Attribute
	{
		public readonly byte[] NullableFlags;

		public NullableAttribute(byte P_0)
		{
			throw null;
		}

		public NullableAttribute(byte[] P_0)
		{
			throw null;
		}
	}
	internal sealed class NullableContextAttribute : Attribute
	{
		public readonly byte Flag;

		public NullableContextAttribute(byte P_0)
		{
			throw null;
		}
	}
}
internal class UnitySourceGeneratedAssemblyMonoScriptTypes_v1
{
	private struct MonoScriptData
	{
		public byte[] FilePathsData;

		public byte[] TypesData;

		public int TotalTypes;

		public int TotalFiles;

		public bool IsEditorOnly;
	}

	[MethodImpl((MethodImplOptions)256)]
	private static MonoScriptData Get()
	{
		throw null;
	}

	public UnitySourceGeneratedAssemblyMonoScriptTypes_v1()
	{
		throw null;
	}
}
namespace BlackDeck.Sound
{
	public class ClipHaptic : HapticConfig
	{
		public HapticClip Clip;

		public ClipHaptic()
		{
			throw null;
		}
	}
	public class ConstantHaptic : HapticConfig
	{
		public float Amplitude;

		public float Frequency;

		public float Duration;

		public ConstantHaptic()
		{
			throw null;
		}
	}
	public class EmphasisHaptic : HapticConfig
	{
		public float Amplitude;

		public float Frequency;

		public EmphasisHaptic()
		{
			throw null;
		}
	}
	public class PresetHaptic : HapticConfig
	{
		public HapticPatterns.PresetType Preset;

		public PresetHaptic()
		{
			throw null;
		}
	}
	internal class SoundConfig : ScriptableObject, IConfigSound, IAutoConfigurable
	{
		private float spamDelay;

		private List<AudioClip> clipsList;

		public float SpamDelay
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<AudioClip> ClipsList
		{
			get
			{
				throw null;
			}
		}

		public void UpdateConfig(bool strict)
		{
			throw null;
		}

		public SoundConfig()
		{
			throw null;
		}
	}
	public class SoundManager : MonoBehaviour, ISound, IModuleFixedUpdate, IModule, IModuleInitialize
	{
		private SoundConfig config;

		private HapticCollection hapticCollection;

		private AudioSource music;

		private GameObject sound;

		private readonly Dictionary<string, AudioClip> _audioClips;

		private readonly List<IAudioData> _spamSound;

		private IConfigSound _configSound;

		private Tween _musicTween;

		private bool _hapticOn;

		public bool GetMusicOn
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public bool GetSoundOn
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public bool GetHapticOn
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public int Order
		{
			get
			{
				throw null;
			}
		}

		HapticCollection ISound.HapticCollection
		{
			get
			{
				throw null;
			}
		}

		public void OnInitialize()
		{
			throw null;
		}

		public void OnDestroy()
		{
			throw null;
		}

		private void Load()
		{
			throw null;
		}

		private void Save()
		{
			throw null;
		}

		public void PlayMusic(ConfigEnums.SoundName name, bool looped)
		{
			throw null;
		}

		public void MusicOff()
		{
			throw null;
		}

		public void MusicOn()
		{
			throw null;
		}

		public AudioSource PlaySounds(ConfigEnums.SoundName name, float volume = 1f, float pitch = 1f)
		{
			throw null;
		}

		public void HideSound(AudioSource audioSource)
		{
			throw null;
		}

		public void SoundOff()
		{
			throw null;
		}

		public void SoundOn()
		{
			throw null;
		}

		public void OnFixedUpdate(float deltaTime)
		{
			throw null;
		}

		void ISound.PlayHaptic(HapticConfig config)
		{
			throw null;
		}

		public void HapticOff()
		{
			throw null;
		}

		public void HapticOn()
		{
			throw null;
		}

		public bool IsHapticSupported()
		{
			throw null;
		}

		public SoundManager()
		{
			throw null;
		}

		private void <MusicOff>b__25_0()
		{
			throw null;
		}
	}
	[Serializable]
	public class AudioData : IAudioData
	{
		public string AudioName
		{
			get
			{
				throw null;
			}
		}

		public float Timer
		{
			get
			{
				throw null;
			}
		}

		public AudioData(string audioName, float timer)
		{
			throw null;
		}
	}
}
