namespace BlackDeck.Sound;

[Nullable(0)]
[NullableContext(1)]
public class SoundManager : MonoBehaviour, ISound, IModuleFixedUpdate, IModule, IModuleInitialize
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass24_0
	{
		[Nullable(0)]
		public SoundManager <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public string clipName; //Field offset: 0x18
		public bool looped; //Field offset: 0x20

		public <>c__DisplayClass24_0() { }

		internal void <PlayMusic>b__0() { }

	}

	[Header("Config")]
	[SerializeField]
	private SoundConfig config; //Field offset: 0x20
	[SerializeField]
	private HapticCollection hapticCollection; //Field offset: 0x28
	[Header("Objects")]
	[SerializeField]
	private AudioSource music; //Field offset: 0x30
	[SerializeField]
	private GameObject sound; //Field offset: 0x38
	private readonly Dictionary<String, AudioClip> _audioClips; //Field offset: 0x40
	private readonly List<IAudioData> _spamSound; //Field offset: 0x48
	private IConfigSound _configSound; //Field offset: 0x50
	private Tween _musicTween; //Field offset: 0x58
	[CompilerGenerated]
	private bool <GetMusicOn>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private bool <GetSoundOn>k__BackingField; //Field offset: 0x61
	private bool _hapticOn; //Field offset: 0x62

	private override HapticCollection BlackDeck.ISound.HapticCollection
	{
		private get { } //Length: 8
	}

	public private override bool GetHapticOn
	{
		 get { } //Length: 8
		private set { } //Length: 12
	}

	public private override bool GetMusicOn
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public private override bool GetSoundOn
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public override int Order
	{
		 get { } //Length: 8
	}

	public SoundManager() { }

	[CompilerGenerated]
	private void <MusicOff>b__25_0() { }

	private override HapticCollection BlackDeck.ISound.get_HapticCollection() { }

	private override void BlackDeck.ISound.PlayHaptic(HapticConfig config) { }

	public override bool get_GetHapticOn() { }

	[CompilerGenerated]
	public override bool get_GetMusicOn() { }

	[CompilerGenerated]
	public override bool get_GetSoundOn() { }

	public override int get_Order() { }

	public override void HapticOff() { }

	public override void HapticOn() { }

	public override void HideSound(AudioSource audioSource) { }

	public override bool IsHapticSupported() { }

	private void Load() { }

	public override void MusicOff() { }

	public override void MusicOn() { }

	public void OnDestroy() { }

	public override void OnFixedUpdate(float deltaTime) { }

	public override void OnInitialize() { }

	public override void PlayMusic(SoundName name, bool looped) { }

	public override AudioSource PlaySounds(SoundName name, float volume = 1, float pitch = 1) { }

	private void Save() { }

	private void set_GetHapticOn(bool value) { }

	[CompilerGenerated]
	private void set_GetMusicOn(bool value) { }

	[CompilerGenerated]
	private void set_GetSoundOn(bool value) { }

	public override void SoundOff() { }

	public override void SoundOn() { }

}

