namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class BattleCardUIDeflectEffect : BaseElement
{
	[SerializeField]
	private BattleCardUIDeflectEffectType type; //Field offset: 0x30
	[SerializeField]
	private CanvasGroup canvasGroup; //Field offset: 0x38
	private Tween _tweenMove; //Field offset: 0x40
	private Tween _tweenAlpha; //Field offset: 0x48
	private readonly Vector3 _defaultAnchoredPosition; //Field offset: 0x50

	public BattleCardUIDeflectEffectType Type
	{
		 get { } //Length: 8
	}

	public BattleCardUIDeflectEffect() { }

	[CompilerGenerated]
	private void <Setup>g__Action|7_0() { }

	public BattleCardUIDeflectEffectType get_Type() { }

	public virtual void ResetElement() { }

	private void ResetTween() { }

	public void Setup() { }

}

