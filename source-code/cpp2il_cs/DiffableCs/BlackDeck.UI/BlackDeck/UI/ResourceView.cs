namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ResourceView : BaseElement
{
	private const string CountString = "x{0}"; //Field offset: 0x0
	[SerializeField]
	private DownloadImage icon; //Field offset: 0x30
	[SerializeField]
	private TMP_Text countText; //Field offset: 0x38
	private ResourceType _resourceType; //Field offset: 0x40

	public ResourceType ResourceType
	{
		 get { } //Length: 8
	}

	public ResourceView() { }

	public ResourceType get_ResourceType() { }

	public virtual void ResetElement() { }

	public void Setup(ResourceType resourceType, int amount) { }

}

