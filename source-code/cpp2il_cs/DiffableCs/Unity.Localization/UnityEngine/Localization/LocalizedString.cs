namespace UnityEngine.Localization;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
public class LocalizedString : LocalizedReference, IVariableGroup, IDictionary<String, IVariable>, ICollection<KeyValuePair`2<String, IVariable>>, IEnumerable<KeyValuePair`2<String, IVariable>>, IEnumerable, IVariableValueChanged, IVariable, IDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<VariableNameValuePair, IVariable> <>9__43_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal IVariable <get_Values>b__43_0(VariableNameValuePair s) { }

	}

	[CompilerGenerated]
	private sealed class <GetEnumerator>d__58 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public LocalizedString <>4__this; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private Enumerator<String, VariableNameValuePair> <>7__wrap1; //Field offset: 0x28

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
		public <GetEnumerator>d__58(int <>1__state) { }

		private void <>m__Finally1() { }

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

	[CompilerGenerated]
	private sealed class <System-Collections-Generic-IEnumerable<System-Collections-Generic-KeyValuePair<System-String,UnityEngine-Localization-SmartFormat-PersistentVariables-IVariable>>-GetEnumerator>d__57 : IEnumerator<KeyValuePair`2<String, IVariable>>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private KeyValuePair<String, IVariable> <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public LocalizedString <>4__this; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private Enumerator<String, VariableNameValuePair> <>7__wrap1; //Field offset: 0x30

		private override KeyValuePair<String, IVariable> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,UnityEngine.Localization.SmartFormat.PersistentVariables.IVariable>>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 12
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 92
		}

		[DebuggerHidden]
		public <System-Collections-Generic-IEnumerable<System-Collections-Generic-KeyValuePair<System-String,UnityEngine-Localization-SmartFormat-PersistentVariables-IVariable>>-GetEnumerator>d__57(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override KeyValuePair<String, IVariable> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,UnityEngine.Localization.SmartFormat.PersistentVariables.IVariable>>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[Nullable(0)]
	private struct ChainedLocalVariablesGroup : IVariableGroup
	{
		[CompilerGenerated]
		private IVariableGroup <ParentGroup>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private IVariableGroup <Group>k__BackingField; //Field offset: 0x8

		private IVariableGroup Group
		{
			[CompilerGenerated]
			[IsReadOnly]
			private get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		private IVariableGroup ParentGroup
		{
			[CompilerGenerated]
			[IsReadOnly]
			private get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public ChainedLocalVariablesGroup(IVariableGroup group, IVariableGroup parent) { }

		[CompilerGenerated]
		[IsReadOnly]
		private IVariableGroup get_Group() { }

		[CompilerGenerated]
		[IsReadOnly]
		private IVariableGroup get_ParentGroup() { }

		[CompilerGenerated]
		private void set_Group(IVariableGroup value) { }

		[CompilerGenerated]
		private void set_ParentGroup(IVariableGroup value) { }

		public override bool TryGetValue(string key, out IVariable value) { }

	}

	[NullableContext(0)]
	internal sealed class ChangeHandler : MulticastDelegate
	{

		public ChangeHandler(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(string value, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		[NullableContext(1)]
		public override void Invoke(string value) { }

	}

	[Nullable(0)]
	private struct StringTableEntryVariable : IVariableGroup
	{
		private readonly string m_Localized; //Field offset: 0x0
		private readonly StringTableEntry m_StringTableEntry; //Field offset: 0x8

		public StringTableEntryVariable(string localized, StringTableEntry entry) { }

		public virtual string ToString() { }

		public override bool TryGetValue(string key, out IVariable value) { }

	}

	[SerializeField]
	private List<VariableNameValuePair> m_LocalVariables; //Field offset: 0x58
	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	private CallbackArray<ChangeHandler> m_ChangeHandler; //Field offset: 0x60
	private string m_CurrentStringChangedValue; //Field offset: 0x88
	private readonly Dictionary<String, VariableNameValuePair> m_VariableLookup; //Field offset: 0x90
	private readonly List<IVariableValueChanged> m_UsedVariables; //Field offset: 0x98
	private Action<IVariable> m_OnVariableChanged; //Field offset: 0xA0
	private Action<Locale> m_SelectedLocaleChanged; //Field offset: 0xA8
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 0, 1, 1})]
	private Action<AsyncOperationHandle`1<TableEntryResult<StringTable, StringTableEntry>>> m_AutomaticLoadingCompleted; //Field offset: 0xB0
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 0, 1, 1})]
	private Action<AsyncOperationHandle`1<TableEntryResult<StringTable, StringTableEntry>>> m_CompletedSourceValue; //Field offset: 0xB8
	private bool m_WaitingForVariablesEndUpdate; //Field offset: 0xC0
	[CompilerGenerated]
	private Action<IVariable> ValueChanged; //Field offset: 0xC8
	[CompilerGenerated]
	private IList<Object> <Arguments>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 1})]
	private AsyncOperationHandle<TableEntryResult<StringTable, StringTableEntry>> <CurrentLoadingOperationHandle>k__BackingField; //Field offset: 0xD8

	public event ChangeHandler StringChanged
	{
		 add { } //Length: 376
		 remove { } //Length: 144
	}

	public override event Action<IVariable> ValueChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public IList<Object> Arguments
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override int Count
	{
		 get { } //Length: 80
	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 1})]
	public internal AsyncOperationHandle<TableEntryResult<StringTable, StringTableEntry>> CurrentLoadingOperationHandle
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		internal set { } //Length: 32
	}

	internal virtual bool ForceSynchronous
	{
		internal get { } //Length: 112
	}

	public bool HasChangeHandler
	{
		 get { } //Length: 68
	}

	public override bool IsReadOnly
	{
		 get { } //Length: 8
	}

	public override IVariable Item
	{
		 get { } //Length: 100
		 set { } //Length: 4
	}

	public override ICollection<String> Keys
	{
		 get { } //Length: 80
	}

	public override ICollection<IVariable> Values
	{
		 get { } //Length: 336
	}

	public LocalizedString(TableReference tableReference, TableEntryReference entryReference) { }

	public LocalizedString() { }

	public override void Add(KeyValuePair<String, IVariable> item) { }

	public override void Add(string name, IVariable variable) { }

	public void add_StringChanged(ChangeHandler value) { }

	[CompilerGenerated]
	public override void add_ValueChanged(Action<IVariable> value) { }

	private void AutomaticLoadingCompleted(AsyncOperationHandle<TableEntryResult<StringTable, StringTableEntry>> loadOperation) { }

	public override void Clear() { }

	private void ClearLoadingOperation() { }

	private void CompletedSourceValue(AsyncOperationHandle<TableEntryResult<StringTable, StringTableEntry>> _) { }

	public override bool Contains(KeyValuePair<String, IVariable> item) { }

	public override bool ContainsKey(string name) { }

	public override void CopyTo(KeyValuePair<String, IVariable>[] array, int arrayIndex) { }

	protected virtual void Finalize() { }

	protected private virtual void ForceUpdate() { }

	[CompilerGenerated]
	public IList<Object> get_Arguments() { }

	public override int get_Count() { }

	[CompilerGenerated]
	public AsyncOperationHandle<TableEntryResult<StringTable, StringTableEntry>> get_CurrentLoadingOperationHandle() { }

	internal virtual bool get_ForceSynchronous() { }

	public bool get_HasChangeHandler() { }

	public override bool get_IsReadOnly() { }

	public override IVariable get_Item(string name) { }

	public override ICollection<String> get_Keys() { }

	public override ICollection<IVariable> get_Values() { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__58))]
	public override IEnumerator GetEnumerator() { }

	public string GetLocalizedString(Object[] arguments) { }

	public string GetLocalizedString() { }

	public string GetLocalizedString(IList<Object> arguments) { }

	public AsyncOperationHandle<String> GetLocalizedStringAsync() { }

	public AsyncOperationHandle<String> GetLocalizedStringAsync(Object[] arguments) { }

	public AsyncOperationHandle<String> GetLocalizedStringAsync(IList<Object> arguments) { }

	public override object GetSourceValue(ISelectorInfo selector) { }

	private void HandleLocaleChange(Locale locale) { }

	private void InvokeChangeHandler(string value) { }

	public virtual void OnAfterDeserialize() { }

	private void OnVariableChanged(IVariable globalVariable) { }

	private void OnVariablesSourceUpdateCompleted() { }

	public bool RefreshString() { }

	public override bool Remove(KeyValuePair<String, IVariable> item) { }

	public override bool Remove(string name) { }

	public void remove_StringChanged(ChangeHandler value) { }

	[CompilerGenerated]
	public override void remove_ValueChanged(Action<IVariable> value) { }

	protected virtual void Reset() { }

	[CompilerGenerated]
	public void set_Arguments(IList<Object> value) { }

	[CompilerGenerated]
	internal void set_CurrentLoadingOperationHandle(AsyncOperationHandle<TableEntryResult<StringTable, StringTableEntry>> value) { }

	public override void set_Item(string name, IVariable value) { }

	[IteratorStateMachine(typeof(<System-Collections-Generic-IEnumerable<System-Collections-Generic-KeyValuePair<System-String,UnityEngine-Localization-SmartFormat-PersistentVariables-IVariable>>-GetEnumerator>d__57))]
	private override IEnumerator<KeyValuePair`2<String, IVariable>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<System.String,UnityEngine.Localization.SmartFormat.PersistentVariables.IVariable>>.GetEnumerator() { }

	private override void System.IDisposable.Dispose() { }

	public override bool TryGetValue(string name, out IVariable value) { }

	private void UpdateVariableListeners(List<IVariableValueChanged> variables) { }

}

