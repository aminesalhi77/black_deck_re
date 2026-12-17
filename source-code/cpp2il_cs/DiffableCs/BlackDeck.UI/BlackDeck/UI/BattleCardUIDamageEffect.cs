namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class BattleCardUIDamageEffect : BaseElement
{
	[SerializeField]
	private BattleCardUIDamageEffectType type; //Field offset: 0x30
	[SerializeField]
	private CanvasGroup canvasGroup; //Field offset: 0x38
	[SerializeField]
	private TMP_Text text; //Field offset: 0x40
	private Tween _tweenScale; //Field offset: 0x48
	private Tween _tweenAlpha; //Field offset: 0x50
	[Nullable(2)]
	private Action _tweenCallback; //Field offset: 0x58
	private Vector3 _defaultScale; //Field offset: 0x60
	[Nullable(2)]
	private RectTransform _targetRect; //Field offset: 0x70

	public BattleCardUIDamageEffectType Type
	{
		 get { } //Length: 8
	}

	public BattleCardUIDamageEffect() { }

	[CompilerGenerated]
	private void <Setup>g__Action|10_0() { }

	public BattleCardUIDamageEffectType get_Type() { }

	public virtual void ResetElement() { }

	private void ResetTween() { }

	public void Setup(RectTransform target, BigNumber damage, Action callback) { }

	private void TweenCallback() { }

	private void UpdateState() { }

}

