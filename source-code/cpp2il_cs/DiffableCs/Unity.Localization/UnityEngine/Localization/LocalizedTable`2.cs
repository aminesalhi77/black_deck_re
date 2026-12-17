namespace UnityEngine.Localization;

[Nullable(0)]
[NullableContext(1)]
public abstract class LocalizedTable
{
	[NullableContext(0)]
	internal sealed class ChangeHandler : MulticastDelegate
	{

		public ChangeHandler(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(TTable value, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		[NullableContext(1)]
		public override void Invoke(TTable value) { }

	}

	[SerializeField]
	private TableReference m_TableReference; //Field offset: 0x0
	[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 0, 0})]
	private CallbackArray<ChangeHandler<TTable, TEntry>> m_ChangeHandler; //Field offset: 0x0
	private Action<Locale> m_SelectedLocaleChanged; //Field offset: 0x0
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	private AsyncOperationHandle<TTable> <CurrentLoadingOperationHandle>k__BackingField; //Field offset: 0x0

	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 0})]
	public event ChangeHandler<TTable, TEntry> TableChanged
	{
		 add { } //Length: 392
		 remove { } //Length: 96
	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	[Obsolete("CurrentLoadingOperation is deprecated, use CurrentLoadingOperationHandle instead.")]
	public Nullable<AsyncOperationHandle`1<TTable>> CurrentLoadingOperation
	{
		 get { } //Length: 168
	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	public internal AsyncOperationHandle<TTable> CurrentLoadingOperationHandle
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		internal set { } //Length: 32
	}

	protected abstract LocalizedDatabase<TTable, TEntry> Database
	{
		 get { } //Length: 0
	}

	public bool IsEmpty
	{
		 get { } //Length: 92
	}

	public TableReference TableReference
	{
		 get { } //Length: 12
		 set { } //Length: 200
	}

	public LocalizedTable`2() { }

	public void add_TableChanged(ChangeHandler<TTable, TEntry> value) { }

	private void AutomaticLoadingCompleted(AsyncOperationHandle<TTable> loadOperation) { }

	private void ClearLoadingOperation() { }

	protected void ForceUpdate() { }

	public Nullable<AsyncOperationHandle`1<TTable>> get_CurrentLoadingOperation() { }

	[CompilerGenerated]
	public AsyncOperationHandle<TTable> get_CurrentLoadingOperationHandle() { }

	protected abstract LocalizedDatabase<TTable, TEntry> get_Database() { }

	public bool get_IsEmpty() { }

	public TableReference get_TableReference() { }

	public TTable GetTable() { }

	public AsyncOperationHandle<TTable> GetTableAsync() { }

	private void HandleLocaleChange(Locale _) { }

	private void InvokeChangeHandler(TTable value) { }

	public void remove_TableChanged(ChangeHandler<TTable, TEntry> value) { }

	[CompilerGenerated]
	internal void set_CurrentLoadingOperationHandle(AsyncOperationHandle<TTable> value) { }

	public void set_TableReference(TableReference value) { }

	public virtual string ToString() { }

}

