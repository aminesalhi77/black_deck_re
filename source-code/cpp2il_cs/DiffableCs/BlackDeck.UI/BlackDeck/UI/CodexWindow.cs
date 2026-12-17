namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CodexWindow : BaseWindow
{
	[SerializeField]
	private RectTransform fractionContainer; //Field offset: 0x118
	[SerializeField]
	private TMP_Text cardCounterText; //Field offset: 0x120
	[SerializeField]
	private CodexProgressPanel codexProgressPanel; //Field offset: 0x128
	private IFeatureCodex _featureCodex; //Field offset: 0x130
	private IFeatureFoil _featureFoil; //Field offset: 0x138
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x140
	private bool _isDirty; //Field offset: 0x148
	private readonly List<CodexFractionPanel> _items; //Field offset: 0x150

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public CodexWindow() { }

	public virtual WindowType get_WindowType() { }

	protected virtual void OnOpen() { }

	public virtual void OnVisible() { }

	private void RefreshAll() { }

	private void RefreshCardCounters() { }

	private void RefreshFractionList() { }

	protected virtual void ResetWindow() { }

	private void SetDirty() { }

	private void Update() { }

}

