namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class FeatureUnlockWindow : BaseWindowWithData<FeatureUnlockWindowData>
{
	[SerializeField]
	private TextMeshProUGUI label; //Field offset: 0x120
	[SerializeField]
	private TextMeshProUGUI description; //Field offset: 0x128
	[SerializeField]
	private DownloadImage image; //Field offset: 0x130
	private LockFeature _feature; //Field offset: 0x138
	private IFeatureUnlock _featureUnlock; //Field offset: 0x140

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public FeatureUnlockWindow() { }

	public virtual WindowType get_WindowType() { }

	public virtual void Hide(bool animated = true) { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

}

