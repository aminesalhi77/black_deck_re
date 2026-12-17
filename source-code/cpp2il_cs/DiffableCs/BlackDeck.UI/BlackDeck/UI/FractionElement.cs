namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class FractionElement : BaseElement
{
	[CompilerGenerated]
	private static Action<FractionElement> OnSelectedChanged; //Field offset: 0x0
	[SerializeField]
	private Color maxBonusColor; //Field offset: 0x30
	[SerializeField]
	private DownloadImage fractionImage; //Field offset: 0x40
	[SerializeField]
	private TextMeshProUGUI level; //Field offset: 0x48
	[SerializeField]
	private TextMeshProUGUI maxText; //Field offset: 0x50
	[SerializeField]
	private TextMeshProUGUI bonusValue; //Field offset: 0x58
	[SerializeField]
	private Image background; //Field offset: 0x60
	[SerializeField]
	private Image circle; //Field offset: 0x68
	[SerializeField]
	private Image heart; //Field offset: 0x70
	[SerializeField]
	private GameObject selectFrame; //Field offset: 0x78
	[SerializeField]
	private GameObject maxLevelHeard; //Field offset: 0x80
	private IFeatureTownHall _featureTownHall; //Field offset: 0x88
	public FractionSettings FractionSettings; //Field offset: 0x90
	public FractionType FractionType; //Field offset: 0xD8
	private bool isFirst; //Field offset: 0xDC

	public static event Action<FractionElement> OnSelectedChanged
	{
		[CompilerGenerated]
		 add { } //Length: 204
		[CompilerGenerated]
		 remove { } //Length: 204
	}

	private string BonusText
	{
		private get { } //Length: 264
	}

	private string CurrentLevelText
	{
		private get { } //Length: 264
	}

	public FractionElement() { }

	[CompilerGenerated]
	public static void add_OnSelectedChanged(Action<FractionElement> value) { }

	public void ChangeColor(FractionSettings fractionSettings) { }

	private void CheckLevel() { }

	private void CheckMaxLevel() { }

	private string get_BonusText() { }

	private string get_CurrentLevelText() { }

	[UsedImplicitly]
	public void OnCLick() { }

	public virtual void OnCreate() { }

	private void OnDestroy() { }

	[CompilerGenerated]
	public static void remove_OnSelectedChanged(Action<FractionElement> value) { }

	public virtual void ResetElement() { }

	private void SelectElement(FractionElement element) { }

	public void Setup(FractionSettings fractionSettings, FractionType fractionType) { }

	private void Upgraded(FractionType fractionType) { }

}

