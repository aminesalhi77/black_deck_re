namespace BlackDeck.UI;

[ExecuteInEditMode]
[Nullable(0)]
[NullableContext(1)]
public abstract class CardBaseUI : PoolElement
{
	[SerializeField]
	private RectTransform transformRect; //Field offset: 0x50
	[SerializeField]
	[Space]
	private RectTransform shadow; //Field offset: 0x58
	[SerializeField]
	private CanvasGroup shadowCanvas; //Field offset: 0x60
	[SerializeField]
	[Space]
	private Shadow shadowEffect; //Field offset: 0x68
	[SerializeField]
	[Space]
	protected DownloadImage image; //Field offset: 0x70
	[SerializeField]
	private float originWight; //Field offset: 0x78
	[SerializeField]
	private float originHeight; //Field offset: 0x7C
	private bool _isInitShadowShow; //Field offset: 0x80
	private bool _isShadowShow; //Field offset: 0x81
	private Tween _shadowTween; //Field offset: 0x88

	protected CardBaseUI() { }

	[CompilerGenerated]
	private void <SetStateShadow>b__14_0() { }

	protected abstract bool RarityFrameVisible() { }

	public virtual void ResetElement() { }

	protected void SetStateShadow(bool state, bool fast = true) { }

	protected void SetStateShadowEffect(bool state) { }

	protected override void SetupImage(string cardID) { }

	protected void SetupImageMaterial(Material material) { }

	public void UpdateUI() { }

}

