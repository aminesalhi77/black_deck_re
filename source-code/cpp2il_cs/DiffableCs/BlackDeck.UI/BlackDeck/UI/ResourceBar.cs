namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ResourceBar : BaseElement
{
	[SerializeField]
	private TMP_Text _label; //Field offset: 0x30
	[SerializeField]
	private DownloadImage _icon; //Field offset: 0x38
	private IFeatureResources _featureResources; //Field offset: 0x40
	private ResourceType _resourceType; //Field offset: 0x48

	public ResourceBar() { }

	public virtual void OnCreate() { }

	public void OnPlusButtonClick() { }

	public virtual void ResetElement() { }

	public void Setup(ResourceType resourceType) { }

	private void UpdateLabel() { }

}

