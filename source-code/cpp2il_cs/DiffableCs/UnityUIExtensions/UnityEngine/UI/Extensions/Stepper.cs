namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Stepper")]
[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(RectTransform))]
public class Stepper : UIBehaviour
{
	[CompilerGenerated]
	private sealed class <DelayedInit>d__38 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public Stepper <>4__this; //Field offset: 0x20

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
		public <DelayedInit>d__38(int <>1__state) { }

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
	internal class StepperValueChangedEvent : UnityEvent<Int32>
	{

		public StepperValueChangedEvent() { }

	}

	private Selectable[] _sides; //Field offset: 0x20
	[SerializeField]
	[Tooltip("The current step value of the control")]
	private int _value; //Field offset: 0x28
	[SerializeField]
	[Tooltip("The minimum step value allowed by the control. When reached it will disable the '-' button")]
	private int _minimum; //Field offset: 0x2C
	[SerializeField]
	[Tooltip("The maximum step value allowed by the control. When reached it will disable the '+' button")]
	private int _maximum; //Field offset: 0x30
	[SerializeField]
	[Tooltip("The step increment used to increment / decrement the step value")]
	private int _step; //Field offset: 0x34
	[SerializeField]
	[Tooltip("Does the step value loop around from end to end")]
	private bool _wrap; //Field offset: 0x38
	[SerializeField]
	[Tooltip("A GameObject with an Image to use as a separator between segments. Size of the RectTransform will determine the size of the separator used.\nNote, make sure to disable the separator GO so that it does not affect the scene")]
	private Graphic _separator; //Field offset: 0x40
	private float _separatorWidth; //Field offset: 0x48
	[SerializeField]
	private StepperValueChangedEvent _onValueChanged; //Field offset: 0x50

	public int maximum
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int minimum
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public StepperValueChangedEvent onValueChanged
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Graphic separator
	{
		 get { } //Length: 8
		 set { } //Length: 44
	}

	private float separatorWidth
	{
		private get { } //Length: 264
	}

	public Selectable[] sides
	{
		 get { } //Length: 72
	}

	public int step
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int value
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool wrap
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	protected Stepper() { }

	internal static Sprite CutSprite(Sprite sprite, bool leftmost) { }

	[IteratorStateMachine(typeof(<DelayedInit>d__38))]
	private IEnumerator DelayedInit() { }

	private void DisableAtExtremes(Selectable[] sides) { }

	public int get_maximum() { }

	public int get_minimum() { }

	public StepperValueChangedEvent get_onValueChanged() { }

	public Graphic get_separator() { }

	private float get_separatorWidth() { }

	public Selectable[] get_sides() { }

	public int get_step() { }

	public int get_value() { }

	public bool get_wrap() { }

	private Selectable[] GetSides() { }

	public void LayoutSides(Selectable[] sides = null) { }

	protected virtual void OnEnable() { }

	private void RecreateSprites(Selectable[] sides) { }

	public void set_maximum(int value) { }

	public void set_minimum(int value) { }

	public void set_onValueChanged(StepperValueChangedEvent value) { }

	public void set_separator(Graphic value) { }

	public void set_step(int value) { }

	public void set_value(int value) { }

	public void set_wrap(bool value) { }

	protected virtual void Start() { }

	private void Step(int amount) { }

	public void StepDown() { }

	public void StepUp() { }

}

