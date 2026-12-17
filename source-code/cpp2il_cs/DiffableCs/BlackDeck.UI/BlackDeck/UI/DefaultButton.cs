namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class DefaultButton : ButtonController
{
	[SerializeField]
	[Space]
	private RectTransform button; //Field offset: 0xF0
	[SerializeField]
	private bool isNoSound; //Field offset: 0xF8
	private Vector3 _startScale; //Field offset: 0xFC
	private Vector3 _endScale; //Field offset: 0x108
	private Tween _scaleTween; //Field offset: 0x118
	private bool _ignoreClick; //Field offset: 0x120
	[CompilerGenerated]
	private bool <IsAnimated>k__BackingField; //Field offset: 0x121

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

	public DefaultButton() { }

	private void AnimTween(float time, Vector3 size) { }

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

	protected virtual void Start() { }

	private void StopTween() { }

}

