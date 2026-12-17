namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class HintScrollEffect : BaseElement
{
	[SerializeField]
	private EffectScroll scroll; //Field offset: 0x30
	[SerializeField]
	private ScrollSnapBase scrollSnap; //Field offset: 0x38
	[SerializeField]
	private RectTransform fingerTransform; //Field offset: 0x40
	[SerializeField]
	private CanvasGroup fingerCanvasGroup; //Field offset: 0x48
	private Sequence _hintTween; //Field offset: 0x50
	[CompilerGenerated]
	private bool <IsHint>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private bool <IsLeft>k__BackingField; //Field offset: 0x59
	private bool _isNotEndDrag; //Field offset: 0x5A

	public bool IsHint
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public bool IsLeft
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public HintScrollEffect() { }

	[CompilerGenerated]
	public bool get_IsHint() { }

	[CompilerGenerated]
	public bool get_IsLeft() { }

	private void LateUpdate() { }

	public virtual void ResetElement() { }

	private void ResetHintEffect(bool isCheckPosition) { }

	private void ResetScrollSnap() { }

	[CompilerGenerated]
	public void set_IsHint(bool value) { }

	[CompilerGenerated]
	public void set_IsLeft(bool value) { }

	private void SetHintEffect() { }

}

