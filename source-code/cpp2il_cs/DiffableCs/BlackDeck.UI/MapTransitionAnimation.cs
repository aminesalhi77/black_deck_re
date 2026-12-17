//Type is in global namespace

[Nullable(0)]
[NullableContext(1)]
public class MapTransitionAnimation : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		[Nullable(0)]
		public Action callBack; //Field offset: 0x10
		[Nullable(0)]
		public MapTransitionAnimation <>4__this; //Field offset: 0x18

		public <>c__DisplayClass12_0() { }

		internal void <PlayTransition>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_0
	{
		[Nullable(0)]
		public Action callBack; //Field offset: 0x10

		public <>c__DisplayClass13_0() { }

		internal void <Close>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		[Nullable(0)]
		public Action callBack; //Field offset: 0x10

		public <>c__DisplayClass14_0() { }

		internal void <Open>b__0() { }

	}

	[Header("Settings")]
	[Header("Scheme: Close -> Await -> Open")]
	[SerializeField]
	private float m_TimeClose; //Field offset: 0x20
	[SerializeField]
	private float m_TimeAwait; //Field offset: 0x24
	[SerializeField]
	private float m_TimeOpen; //Field offset: 0x28
	[SerializeField]
	private AnimationCurve m_CloseCurve; //Field offset: 0x30
	[SerializeField]
	private AnimationCurve m_OpenCurve; //Field offset: 0x38
	[Header("Other")]
	[SerializeField]
	private RectTransform m_LeftOpenPosition; //Field offset: 0x40
	[SerializeField]
	private RectTransform m_RightOpenPosition; //Field offset: 0x48
	[SerializeField]
	private RectTransform m_ClosePosition; //Field offset: 0x50
	[SerializeField]
	[Space]
	private RectTransform m_LeftBlind; //Field offset: 0x58
	[SerializeField]
	private RectTransform m_RightBlind; //Field offset: 0x60
	private Tween _tween1; //Field offset: 0x68
	private Tween _tween2; //Field offset: 0x70

	public MapTransitionAnimation() { }

	private void Close(Action callBack = null, float delay = 0) { }

	private void Open(Action callBack, float delay = 0) { }

	public void PlayTransition(Action callBack = null, float delay = 0) { }

}

