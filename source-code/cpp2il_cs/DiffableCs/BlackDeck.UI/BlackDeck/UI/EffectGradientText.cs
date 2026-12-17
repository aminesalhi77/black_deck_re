namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class EffectGradientText : MonoBehaviour
{
	[SerializeField]
	private TMP_Text label; //Field offset: 0x20
	[SerializeField]
	private int affectedLines; //Field offset: 0x28
	[SerializeField]
	[Space]
	private bool useConfig; //Field offset: 0x2C
	[SerializeField]
	private EffectGradientTextConfig config; //Field offset: 0x30
	[SerializeField]
	[Space]
	private Gradient topGradient; //Field offset: 0x38
	[SerializeField]
	private Gradient bottomGradient; //Field offset: 0x40
	[SerializeField]
	private float scale; //Field offset: 0x48
	[Range(0, 1)]
	[SerializeField]
	[Space]
	private float shift; //Field offset: 0x4C
	[SerializeField]
	private bool isTopInvert; //Field offset: 0x50
	[SerializeField]
	private bool isBottomInvert; //Field offset: 0x51
	[SerializeField]
	[Space]
	private float animationDuration; //Field offset: 0x54
	[Range(0, 1)]
	[SerializeField]
	private float shiftEndValue; //Field offset: 0x58
	[SerializeField]
	private Ease ease; //Field offset: 0x5C
	private Tween _tween; //Field offset: 0x60
	private float _startShiftValue; //Field offset: 0x68

	public EffectGradientText() { }

	[ContextMenu("ApplyConfig")]
	private void ApplyConfig() { }

	private Tween DoShift() { }

	private float GetShift() { }

	private float Loop(float value) { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnValidate() { }

	public void SetLabel(TMP_Text textLabel) { }

	private void SetShift(float value) { }

	private void Start() { }

	private void UpdateGradient() { }

}

