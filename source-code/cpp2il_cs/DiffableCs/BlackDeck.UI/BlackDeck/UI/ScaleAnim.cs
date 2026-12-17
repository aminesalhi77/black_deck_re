namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ScaleAnim : MonoBehaviour
{
	[SerializeField]
	private float minSize; //Field offset: 0x20
	[SerializeField]
	private float maxSize; //Field offset: 0x24
	[SerializeField]
	[Space]
	private float time; //Field offset: 0x28
	private Tween _scaleTween; //Field offset: 0x30
	private RectTransform _rect; //Field offset: 0x38

	public ScaleAnim() { }

	[CompilerGenerated]
	private void <OnEnable>g__Action1|6_0() { }

	[CompilerGenerated]
	private void <OnEnable>g__Action2|6_1() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

}

