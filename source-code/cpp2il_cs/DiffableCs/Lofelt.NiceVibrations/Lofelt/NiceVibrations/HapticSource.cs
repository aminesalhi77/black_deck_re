namespace Lofelt.NiceVibrations;

[AddComponentMenu("Nice Vibrations/Haptic Source")]
[Nullable(0)]
[NullableContext(1)]
public class HapticSource : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal void <.cctor>b__22_0() { }

		internal void <.cctor>b__22_1() { }

	}

	private const int DEFAULT_PRIORITY = 128; //Field offset: 0x0
	private static HapticSource loadedHapticSource; //Field offset: 0x0
	private static HapticSource lastPlayedHapticSource; //Field offset: 0x8
	public HapticClip clip; //Field offset: 0x20
	public int priority; //Field offset: 0x28
	private float seekTime; //Field offset: 0x2C
	[SerializeField]
	private PresetType _fallbackPreset; //Field offset: 0x30
	[SerializeField]
	private bool _loop; //Field offset: 0x34
	[SerializeField]
	private float _level; //Field offset: 0x38
	[SerializeField]
	private float _frequencyShift; //Field offset: 0x3C

	[DefaultValue(PresetType::None (-1))]
	public PresetType fallbackPreset
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DefaultValue(0)]
	public float frequencyShift
	{
		 get { } //Length: 8
		 set { } //Length: 132
	}

	[DefaultValue(1)]
	public float level
	{
		 get { } //Length: 8
		 set { } //Length: 132
	}

	[DefaultValue(False)]
	public bool loop
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	private static HapticSource() { }

	public HapticSource() { }

	private bool CanPlay() { }

	public PresetType get_fallbackPreset() { }

	public float get_frequencyShift() { }

	public float get_level() { }

	public bool get_loop() { }

	private bool IsLoaded() { }

	public void OnDisable() { }

	public void Play() { }

	public void Seek(float time) { }

	public void set_fallbackPreset(PresetType value) { }

	public void set_frequencyShift(float value) { }

	public void set_level(float value) { }

	public void set_loop(bool value) { }

	public void Stop() { }

}

