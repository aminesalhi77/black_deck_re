namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class UniversalTopBarItem : BaseElement
{
	[SerializeField]
	private TMP_Text label; //Field offset: 0x30
	[SerializeField]
	private DownloadImage icon; //Field offset: 0x38
	[SerializeField]
	[Space]
	private Vector2 sizeGap; //Field offset: 0x40
	[SerializeField]
	private float charSize; //Field offset: 0x48
	private IFeatureResources _featureResources; //Field offset: 0x50
	private ResourceType _resourceType; //Field offset: 0x58
	[Nullable(2)]
	private string _softCurrency; //Field offset: 0x60

	public UniversalTopBarItem() { }

	public virtual void OnCreate() { }

	private void OnSoftCurrencyChanged(IEventBase eventBase) { }

	public virtual void ResetElement() { }

	private void SetIcon(string iconName) { }

	private void SetLabel(string value) { }

	public void Setup(ResourceType resourceType) { }

	public void Setup(string softCurrency) { }

	public void ShowInfoPopUp() { }

	private void UpdateResource() { }

	private void UpdateSoftCurrency() { }

}

