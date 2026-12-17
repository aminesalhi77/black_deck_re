namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SubscribeButton : BaseElement
{
	[SerializeField]
	private bool hasDisableState; //Field offset: 0x30
	[SerializeField]
	private DownloadImage subscribeImage; //Field offset: 0x38
	[SerializeField]
	private string disableSpriteName; //Field offset: 0x40
	[SerializeField]
	[Space]
	private RectTransform position; //Field offset: 0x48
	[SerializeField]
	[Space]
	private List<ParticlePlay> effects; //Field offset: 0x50
	private IFeatureSubscribe _subscribeFeature; //Field offset: 0x58
	private bool _state; //Field offset: 0x60

	public SubscribeButton() { }

	private void Activate() { }

	public void OnButtonClick() { }

	public virtual void OnCreate() { }

	private void PlayEffects() { }

	public virtual void ResetElement() { }

	public void Setup() { }

	private void SubscribeChanged() { }

}

