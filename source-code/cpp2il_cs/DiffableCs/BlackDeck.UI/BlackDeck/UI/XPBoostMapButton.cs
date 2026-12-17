namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class XPBoostMapButton : BaseElement
{
	[SerializeField]
	private bool _hasDisableState; //Field offset: 0x30
	[SerializeField]
	private DownloadImage _image; //Field offset: 0x38
	[SerializeField]
	private string _enableSpriteName; //Field offset: 0x40
	[SerializeField]
	private string _disableSpriteName; //Field offset: 0x48
	[SerializeField]
	[Space]
	private RectTransform _position; //Field offset: 0x50
	[SerializeField]
	private DefaultButton _clickButton; //Field offset: 0x58
	[SerializeField]
	[Space]
	private List<ParticlePlay> _effects; //Field offset: 0x60
	private IXPBoostFeature _xpBoostFeature; //Field offset: 0x68
	private bool _state; //Field offset: 0x70

	public XPBoostMapButton() { }

	private void Activate() { }

	private void ClickHandler() { }

	public virtual void OnCreate() { }

	private void PlayEffects() { }

	public virtual void ResetElement() { }

	public void Setup() { }

	private void StateChangedHandler(bool isEnable) { }

}

