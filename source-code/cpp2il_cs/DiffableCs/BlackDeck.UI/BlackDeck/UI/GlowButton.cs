namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GlowButton : ButtonController
{
	private const float StartColorFactor = 0; //Field offset: 0x0
	private const float EndColorFactor = 0.5; //Field offset: 0x0
	[SerializeField]
	[Space]
	private UIEffect effect; //Field offset: 0xF0
	private Tween _scaleTween; //Field offset: 0xF8
	private bool _ignoreClick; //Field offset: 0x100
	[CompilerGenerated]
	private bool <IsAnimated>k__BackingField; //Field offset: 0x101

	public bool IsAnimated
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public virtual bool IsIgnoreClick
	{
		 get { } //Length: 8
	}

	protected override SoundName SoundName
	{
		 get { } //Length: 8
	}

	public GlowButton() { }

	[CompilerGenerated]
	private float <AnimTween>b__19_0() { }

	[CompilerGenerated]
	private void <AnimTween>b__19_1(float val) { }

	private void AnimTween(float time, float colorFactor) { }

	[CompilerGenerated]
	public bool get_IsAnimated() { }

	public virtual bool get_IsIgnoreClick() { }

	protected override SoundName get_SoundName() { }

	protected virtual void OnDestroy() { }

	public virtual void OnPointerClick(PointerEventData eventData) { }

	public virtual void OnPointerDown(PointerEventData eventData) { }

	public virtual void OnPointerExit(PointerEventData eventData) { }

	public virtual void OnPointerUp(PointerEventData eventData) { }

	protected virtual void OnPopulateMesh(VertexHelper vh) { }

	[CompilerGenerated]
	public void set_IsAnimated(bool value) { }

	public virtual void SetMaterialDirty() { }

	public virtual void SetVerticesDirty() { }

	private void StopTween() { }

}

