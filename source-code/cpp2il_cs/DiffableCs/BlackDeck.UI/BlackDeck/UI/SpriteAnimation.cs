namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SpriteAnimation : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<GameObject, Boolean> <>9__16_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <get_IsPremiumFX>b__16_0(GameObject fx) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_0
	{
		public bool value; //Field offset: 0x10

		public <>c__DisplayClass17_0() { }

		internal void <set_IsPremiumFX>b__0(GameObject fx) { }

	}

	[SerializeField]
	private DownloadImage image; //Field offset: 0x30
	[SerializeField]
	private List<SpriteData> sprites; //Field offset: 0x38
	[SerializeField]
	[Space]
	private float waitTime; //Field offset: 0x40
	[SerializeField]
	private float delayTime; //Field offset: 0x44
	[SerializeField]
	[Space]
	private bool play; //Field offset: 0x48
	[SerializeField]
	private bool randomStart; //Field offset: 0x49
	[SerializeField]
	[Space]
	private bool unscaledTime; //Field offset: 0x4A
	[SerializeField]
	[Space]
	private List<GameObject> premiumFx; //Field offset: 0x50
	private float _timer; //Field offset: 0x58
	private float _timerDelay; //Field offset: 0x5C
	private int _number; //Field offset: 0x60
	private bool _autoSetup; //Field offset: 0x64
	private List<Vector2> _spritesScale; //Field offset: 0x68

	public Image Image
	{
		 get { } //Length: 28
	}

	private bool IsPremiumFX
	{
		private get { } //Length: 304
		private set { } //Length: 220
	}

	public SpriteAnimation() { }

	public Image get_Image() { }

	private bool get_IsPremiumFX() { }

	private void NextSprite() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void Play() { }

	public virtual void ResetElement() { }

	private void set_IsPremiumFX(bool value) { }

	private void SetSprite(SpriteData spriteData, Vector2 scale) { }

	public void Setup(List<SpriteData> data = null, List<Vector2> spritesScale = null) { }

	public void Stop() { }

	private float TargetTime() { }

	private void Update() { }

}

