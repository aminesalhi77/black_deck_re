namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class LiveOpsButton : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IBaseWindow, Boolean> <>9__24_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <StartShineAnimation>b__24_0(IBaseWindow w) { }

	}

	private const string ButtonLocalizeKey = "Windows.Event.MainMenuBTN"; //Field offset: 0x0
	[Header("Components")]
	[SerializeField]
	private TMP_Text eventsLabel; //Field offset: 0x30
	[SerializeField]
	private GameObject eventsStarsParticle; //Field offset: 0x38
	[SerializeField]
	private GameObject eventsLightParticle; //Field offset: 0x40
	[SerializeField]
	private GameObject activeEventBack; //Field offset: 0x48
	[SerializeField]
	private DownloadImage eventIconImage; //Field offset: 0x50
	[SerializeField]
	private Image lineImage; //Field offset: 0x58
	[SerializeField]
	private RectTransform lineRect; //Field offset: 0x60
	[SerializeField]
	private RectTransform lineMaskRect; //Field offset: 0x68
	[SerializeField]
	private TimerBarUI eventTimerBar; //Field offset: 0x70
	private IFeatureLiveOps _featureLiveOps; //Field offset: 0x78
	private bool _isActive; //Field offset: 0x80
	private bool _isLocked; //Field offset: 0x81
	private Sequence _shineSequence; //Field offset: 0x88
	private readonly float _shineRepeatTime; //Field offset: 0x90
	private readonly float _shineSpeed; //Field offset: 0x94
	private readonly float _shinePosDelta; //Field offset: 0x98
	private readonly List<String> _activeLiveOpsIds; //Field offset: 0xA0
	private string _tournamentKey; //Field offset: 0xA8
	private readonly string _posTextFormat; //Field offset: 0xB0

	public LiveOpsButton() { }

	[CompilerGenerated]
	private int <UpdateEventsButton>b__22_0(string x, string y) { }

	private void EnableEventsButtonsAnimations(bool isEnable) { }

	public virtual void ResetElement() { }

	public void Setup(IFeatureLiveOps featureLiveOps) { }

	private void StartShineAnimation() { }

	public void UpdateEventsButton() { }

}

