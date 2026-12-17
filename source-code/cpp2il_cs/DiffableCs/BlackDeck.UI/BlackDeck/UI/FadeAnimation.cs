namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(Graphic))]
public class FadeAnimation : MonoBehaviour
{
	[SerializeField]
	private float minAlpha; //Field offset: 0x20
	[SerializeField]
	private float maxAlpha; //Field offset: 0x24
	[SerializeField]
	[Space]
	private float time; //Field offset: 0x28
	private Tween _scaleTween; //Field offset: 0x30
	private Graphic _graphic; //Field offset: 0x38
	private Color _startColor; //Field offset: 0x40

	public FadeAnimation() { }

	[CompilerGenerated]
	private void <OnEnable>g__Action1|7_0() { }

	[CompilerGenerated]
	private void <OnEnable>g__Action2|7_1() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

}

