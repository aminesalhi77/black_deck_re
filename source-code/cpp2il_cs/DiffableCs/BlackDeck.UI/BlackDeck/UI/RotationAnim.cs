namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class RotationAnim : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		[Nullable(0)]
		public RotationAnim <>4__this; //Field offset: 0x10
		public Vector3 angle; //Field offset: 0x18

		public <>c__DisplayClass4_0() { }

		internal void <OnEnable>g__Action|0() { }

	}

	[SerializeField]
	private float time; //Field offset: 0x20
	private Tween _scaleTween; //Field offset: 0x28
	private RectTransform _rect; //Field offset: 0x30

	public RotationAnim() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

}

