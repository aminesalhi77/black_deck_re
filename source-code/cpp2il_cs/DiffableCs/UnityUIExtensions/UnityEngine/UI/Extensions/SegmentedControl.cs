namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Segmented Control/Segmented Control")]
[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(RectTransform))]
public class SegmentedControl : UIBehaviour
{
	[CompilerGenerated]
	private sealed class <DelayedInit>d__27 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public SegmentedControl <>4__this; //Field offset: 0x20

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		[DebuggerHidden]
		public <DelayedInit>d__27(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[NullableContext(0)]
	internal class SegmentSelectedEvent : UnityEvent<Int32>
	{

		public SegmentSelectedEvent() { }

	}

	private Selectable[] m_segments; //Field offset: 0x20
	[SerializeField]
	[Tooltip("A GameObject with an Image to use as a separator between segments. Size of the RectTransform will determine the size of the separator used.\nNote, make sure to disable the separator GO so that it does not affect the scene")]
	private Graphic m_separator; //Field offset: 0x28
	private float m_separatorWidth; //Field offset: 0x30
	[SerializeField]
	[Tooltip("When True, it allows each button to be toggled on/off")]
	private bool m_allowSwitchingOff; //Field offset: 0x34
	[SerializeField]
	[Tooltip("The selected default for the control (zero indexed array)")]
	private int m_selectedSegmentIndex; //Field offset: 0x38
	[SerializeField]
	[Tooltip("Event to fire once the selection has been changed")]
	private SegmentSelectedEvent m_onValueChanged; //Field offset: 0x40
	internal Selectable selectedSegment; //Field offset: 0x48

	public bool allowSwitchingOff
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	public SegmentSelectedEvent onValueChanged
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Selectable[] segments
	{
		 get { } //Length: 72
	}

	public int selectedSegmentIndex
	{
		 get { } //Length: 80
		 set { } //Length: 484
	}

	public Graphic separator
	{
		 get { } //Length: 8
		 set { } //Length: 32
	}

	protected float SeparatorWidth
	{
		 get { } //Length: 264
	}

	protected SegmentedControl() { }

	internal static Sprite CutSprite(Sprite sprite, bool leftmost, bool rightmost) { }

	[IteratorStateMachine(typeof(<DelayedInit>d__27))]
	private IEnumerator DelayedInit() { }

	public bool get_allowSwitchingOff() { }

	public SegmentSelectedEvent get_onValueChanged() { }

	public Selectable[] get_segments() { }

	public int get_selectedSegmentIndex() { }

	public Graphic get_separator() { }

	protected float get_SeparatorWidth() { }

	private Selectable[] GetChildSegments() { }

	public void LayoutSegments() { }

	protected virtual void OnEnable() { }

	private void RecreateSprites() { }

	public void set_allowSwitchingOff(bool value) { }

	public void set_onValueChanged(SegmentSelectedEvent value) { }

	public void set_selectedSegmentIndex(int value) { }

	public void set_separator(Graphic value) { }

	protected virtual void Start() { }

}

