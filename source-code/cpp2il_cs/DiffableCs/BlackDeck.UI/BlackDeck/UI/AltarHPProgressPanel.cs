namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class AltarHPProgressPanel : BaseElement
{
	private const float AnimationDelay = 0.5; //Field offset: 0x0
	private const float AnimationDuration = 0.2; //Field offset: 0x0
	private const float AnimationTextScale = 1.1; //Field offset: 0x0
	private const float AnimationTextDuration = 0.3; //Field offset: 0x0
	[SerializeField]
	private Slider animationProgress; //Field offset: 0x30
	[SerializeField]
	private Slider hpProgress; //Field offset: 0x38
	[SerializeField]
	private TMP_Text hpText; //Field offset: 0x40
	private Tween _animation; //Field offset: 0x48
	private Tween _animationText; //Field offset: 0x50
	private int _value; //Field offset: 0x58
	private int _maxValue; //Field offset: 0x5C

	public AltarHPProgressPanel() { }

	public virtual void ResetElement() { }

	public void SetHP(int value, int maxValue) { }

	public void SetHPAnimation(int value, int maxValue, string hpTextFormat = null) { }

}

