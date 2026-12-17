namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public sealed class ResourcePanel : BaseElement
{
	[SerializeField]
	private DownloadImage image; //Field offset: 0x30
	[SerializeField]
	private TMP_Text resourceText; //Field offset: 0x38

	public ResourcePanel() { }

	public virtual void ResetElement() { }

	public void Setup(ResourceType resourceType, string text) { }

}

