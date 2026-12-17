namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class MapDotStageUI : PoolElement
{
	[SerializeField]
	[Space]
	private GameObject border; //Field offset: 0x50
	[SerializeField]
	private Image dungeonBorderImage; //Field offset: 0x58
	[SerializeField]
	private DownloadImage mainImage; //Field offset: 0x60
	[SerializeField]
	[Space]
	private Image campaignShadowImage; //Field offset: 0x68
	[SerializeField]
	private Image dungeonShadowImage; //Field offset: 0x70
	[SerializeField]
	[Space]
	private Image barImage; //Field offset: 0x78
	[SerializeField]
	private DownloadImage barIcon; //Field offset: 0x80
	[SerializeField]
	private TMP_Text barText; //Field offset: 0x88
	[SerializeField]
	[Space]
	private GameObject stars; //Field offset: 0x90
	[SerializeField]
	private StarController starController; //Field offset: 0x98
	[SerializeField]
	[Space]
	private GameObject circleOn; //Field offset: 0xA0
	[SerializeField]
	private GameObject circleOff; //Field offset: 0xA8
	[SerializeField]
	private GameObject circleCurr; //Field offset: 0xB0
	[SerializeField]
	private GameObject block; //Field offset: 0xB8
	[SerializeField]
	[Space]
	private CanvasGroup fxCanvasGroup; //Field offset: 0xC0
	[SerializeField]
	[Space]
	private GameObject timerLabel; //Field offset: 0xC8
	[SerializeField]
	private TMP_Text timerLabelText; //Field offset: 0xD0
	[SerializeField]
	private TimerBarUI timerBar; //Field offset: 0xD8
	[SerializeField]
	[Space]
	private DefaultButton button; //Field offset: 0xE0
	[SerializeField]
	[Space]
	private GameObject possibleLoot; //Field offset: 0xE8
	[SerializeField]
	private SpriteAnimation possibleLootAnimation; //Field offset: 0xF0
	[SerializeField]
	[Space]
	private Color darkGrey; //Field offset: 0xF8
	[SerializeField]
	private Color lightGrey; //Field offset: 0x108
	[SerializeField]
	private Color yellow; //Field offset: 0x118
	[SerializeField]
	[Space]
	private Sprite greySprite; //Field offset: 0x128
	[SerializeField]
	[Space]
	private RectTransform arrowRect; //Field offset: 0x130
	[SerializeField]
	[Space]
	private ParticlePlay openFX; //Field offset: 0x138
	private bool _isActive; //Field offset: 0x140
	private Action _action; //Field offset: 0x148
	private Action _lockedAction; //Field offset: 0x150
	private Tween _arrowTween; //Field offset: 0x158
	[CompilerGenerated]
	private int <Id>k__BackingField; //Field offset: 0x160

	public private int Id
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public MapDotStageUI() { }

	[CompilerGenerated]
	private void <PlayArrow>g__Action1|44_0() { }

	[CompilerGenerated]
	private void <PlayArrow>g__Action2|44_1() { }

	[CompilerGenerated]
	public int get_Id() { }

	public void OnButtonClick() { }

	private void PlayArrow(bool state) { }

	public void PlayOpenFX(Action onComplete) { }

	public virtual void ResetElement() { }

	private void ResetTimer() { }

	[CompilerGenerated]
	private void set_Id(int value) { }

	public void SetAction(Action action) { }

	private void SetActive() { }

	public void SetActiveDungeon(bool isActive) { }

	public void SetActiveStage(bool isTargetStage) { }

	public void SetId(int id) { }

	public void SetImage(string imageMapID) { }

	public void SetImage(string imageMapID, string iconMapID, Color iconMapColor) { }

	private void SetInactive() { }

	public void SetLabel(string text) { }

	public void SetLockedAction(Action action) { }

	public void SetPossibleLoot(IReadOnlyList<IDataModelItem> items) { }

	public void SetShadow(GameMode gameMode) { }

	public void SetStars(int starsCount) { }

	public void SetState(bool state) { }

	public void SetTimer(bool state, string text) { }

}

