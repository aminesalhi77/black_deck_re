namespace BlackDeck.UI;

[CreateAssetMenu(fileName = "EffectGradientTextConfig", menuName = "ScriptableObject/EffectConfig/EffectGradientTextConfig")]
[Nullable(0)]
[NullableContext(1)]
public class EffectGradientTextConfig : ScriptableObject
{
	public Gradient topGradient; //Field offset: 0x18
	public Gradient bottomGradient; //Field offset: 0x20
	public float scale; //Field offset: 0x28
	[Range(0, 1)]
	[Space]
	public float shift; //Field offset: 0x2C
	public bool isTopInvert; //Field offset: 0x30
	public bool isBottomInvert; //Field offset: 0x31
	[Space]
	public float animationDuration; //Field offset: 0x34
	[Range(0, 1)]
	public float shiftEndValue; //Field offset: 0x38
	public Ease ease; //Field offset: 0x3C

	public EffectGradientTextConfig() { }

}

