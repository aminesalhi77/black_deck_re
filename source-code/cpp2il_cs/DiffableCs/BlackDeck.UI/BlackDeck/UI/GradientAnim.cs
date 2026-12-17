namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GradientAnim : MonoBehaviour
{
	[SerializeField]
	private Gradient gradient; //Field offset: 0x20
	[SerializeField]
	[Space]
	private float time; //Field offset: 0x28
	private Tween _gradientTween; //Field offset: 0x30
	private Image _image; //Field offset: 0x38

	public GradientAnim() { }

	[CompilerGenerated]
	private void <OnEnable>g__Action|5_0() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

}

