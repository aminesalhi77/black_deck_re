namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class UpgradeParamPanel : BaseElement
{
	[SerializeField]
	private CanvasGroup normalState; //Field offset: 0x30
	[SerializeField]
	private CanvasGroup upgradeState; //Field offset: 0x38
	[SerializeField]
	private TMP_Text paramNormalText; //Field offset: 0x40
	[SerializeField]
	private TMP_Text paramUpgradeText; //Field offset: 0x48
	[SerializeField]
	private TMP_Text paramUpgradeUpgradeText; //Field offset: 0x50
	[CompilerGenerated]
	private bool <IsUpgradeState>k__BackingField; //Field offset: 0x58

	public private bool IsUpgradeState
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public UpgradeParamPanel() { }

	[CompilerGenerated]
	public bool get_IsUpgradeState() { }

	public virtual void ResetElement() { }

	[CompilerGenerated]
	private void set_IsUpgradeState(bool value) { }

	public void Setup(string oldValue, string currentValue) { }

}

