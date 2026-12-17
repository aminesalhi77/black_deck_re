namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ClockAnimation : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public Vector3 angle; //Field offset: 0x10
		[Nullable(0)]
		public ClockAnimation <>4__this; //Field offset: 0x20

		public <>c__DisplayClass6_0() { }

		internal void <StartClock>g__Action|0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_1
	{
		public Vector3 angle; //Field offset: 0x10
		[Nullable(0)]
		public ClockAnimation <>4__this; //Field offset: 0x20

		public <>c__DisplayClass6_1() { }

		internal void <StartClock>g__Action|1() { }

	}

	[SerializeField]
	[Space]
	private bool startAtOnce; //Field offset: 0x20
	[SerializeField]
	[Space]
	private RectTransform clockRectBig; //Field offset: 0x28
	[SerializeField]
	private RectTransform clockRectSmall; //Field offset: 0x30
	private Tween _moveClockRectBig; //Field offset: 0x38
	private Tween _moveClockRectSmall; //Field offset: 0x40

	public ClockAnimation() { }

	private void OnDestroy() { }

	private void Start() { }

	public void StartClock() { }

	public void Stop() { }

}

