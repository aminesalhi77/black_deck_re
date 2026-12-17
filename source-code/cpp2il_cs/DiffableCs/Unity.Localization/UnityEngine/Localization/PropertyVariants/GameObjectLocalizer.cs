namespace UnityEngine.Localization.PropertyVariants;

[DisallowMultipleComponent]
[ExecuteAlways]
[Nullable(0)]
[NullableContext(1)]
public class GameObjectLocalizer : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <Start>d__10 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public GameObjectLocalizer <>4__this; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private AsyncOperationHandle<Locale> <localeOp>5__2; //Field offset: 0x28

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
		public <Start>d__10(int <>1__state) { }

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

	[SerializeReference]
	private List<TrackedObject> m_TrackedObjects; //Field offset: 0x20
	private Locale m_CurrentLocale; //Field offset: 0x28
	private ChangeHandler m_LocalizedStringChanged; //Field offset: 0x30
	private bool m_IgnoreChange; //Field offset: 0x38
	[CompilerGenerated]
	private AsyncOperationHandle <CurrentOperation>k__BackingField; //Field offset: 0x40

	internal AsyncOperationHandle CurrentOperation
	{
		[CompilerGenerated]
		internal get { } //Length: 20
		[CompilerGenerated]
		private set { } //Length: 32
	}

	public List<TrackedObject> TrackedObjects
	{
		 get { } //Length: 8
	}

	public GameObjectLocalizer() { }

	[CompilerGenerated]
	private void <RegisterChanges>b__18_0(string _) { }

	public AsyncOperationHandle ApplyLocaleVariant(Locale locale) { }

	public AsyncOperationHandle ApplyLocaleVariant(Locale locale, Locale fallback) { }

	[CompilerGenerated]
	internal AsyncOperationHandle get_CurrentOperation() { }

	public List<TrackedObject> get_TrackedObjects() { }

	public T GetTrackedObject(object target, bool create = true) { }

	public TrackedObject GetTrackedObject(object target) { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void RegisterChanges() { }

	private void RequestUpdate() { }

	private void SelectedLocaleChanged(Locale locale) { }

	[CompilerGenerated]
	private void set_CurrentOperation(AsyncOperationHandle value) { }

	[IteratorStateMachine(typeof(<Start>d__10))]
	private IEnumerator Start() { }

	private void UnregisterChanges() { }

}

