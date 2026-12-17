namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SoulButton : BaseElement
{
	[CompilerGenerated]
	private static Action<SoulButton> OnTap; //Field offset: 0x0
	[SerializeField]
	private ResourceView normalResourceView; //Field offset: 0x30
	[SerializeField]
	private ResourceView disabledResourceView; //Field offset: 0x38
	[SerializeField]
	private SwapStateButton button; //Field offset: 0x40
	[SerializeField]
	private CanvasGroup selectState; //Field offset: 0x48
	private IFeatureCardAscension _featureCardAscension; //Field offset: 0x50
	private ResourceType _resourceType; //Field offset: 0x58

	public static event Action<SoulButton> OnTap
	{
		[CompilerGenerated]
		 add { } //Length: 204
		[CompilerGenerated]
		 remove { } //Length: 204
	}

	public ResourceType ResourceType
	{
		 get { } //Length: 8
	}

	public SoulButton() { }

	[CompilerGenerated]
	public static void add_OnTap(Action<SoulButton> value) { }

	public ResourceType get_ResourceType() { }

	public void OnButtonTap() { }

	[CompilerGenerated]
	public static void remove_OnTap(Action<SoulButton> value) { }

	public virtual void ResetElement() { }

	public void SetSelectState(bool isSelectState) { }

	public void Setup(IResourceItem resource) { }

}

