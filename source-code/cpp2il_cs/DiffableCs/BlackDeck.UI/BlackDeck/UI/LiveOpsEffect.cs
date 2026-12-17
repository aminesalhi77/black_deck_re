namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class LiveOpsEffect : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IBaseWindow, Boolean> <>9__5_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <Setup>b__5_0(IBaseWindow w) { }

	}

	[SerializeField]
	private RectTransform lineRect; //Field offset: 0x20
	[SerializeField]
	private float shineRepeatTime; //Field offset: 0x28
	[SerializeField]
	private float shineSpeed; //Field offset: 0x2C
	[SerializeField]
	private float shinePosDelta; //Field offset: 0x30
	private Sequence _tween; //Field offset: 0x38

	public LiveOpsEffect() { }

	private void OnDisable() { }

	public void Setup() { }

}

