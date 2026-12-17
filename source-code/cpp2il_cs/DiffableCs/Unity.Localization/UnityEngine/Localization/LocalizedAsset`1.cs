namespace UnityEngine.Localization;

public class LocalizedAsset : LocalizedAssetBase, IDisposable
{
	internal sealed class ChangeHandler : MulticastDelegate
	{

		public ChangeHandler(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(TObject value, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		[NullableContext(1)]
		public override void Invoke(TObject value) { }

	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	private class ConvertToObjectOperation : WaitForCurrentOperationAsyncOperationBase<Object>
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c<TObject> <>9; //Field offset: 0x0

			private static <>c() { }

			public <>c() { }

			internal ConvertToObjectOperation<TObject> <.cctor>b__7_0() { }

		}

		[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 0})]
		public static readonly ObjectPool<ConvertToObjectOperation<TObject>> Pool; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private AsyncOperationHandle<TObject> m_Operation; //Field offset: 0x0

		private static ConvertToObjectOperation() { }

		public ConvertToObjectOperation() { }

		protected virtual void Destroy() { }

		protected virtual void Execute() { }

		public void Init(AsyncOperationHandle<TObject> operation) { }

		private void OnCompleted(AsyncOperationHandle<TObject> op) { }

	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 0})]
	private CallbackArray<ChangeHandler<TObject>> m_ChangeHandler; //Field offset: 0x0
	[Nullable(1)]
	private Action<Locale> m_SelectedLocaleChanged; //Field offset: 0x0
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1})]
	private Action<AsyncOperationHandle`1<TObject>> m_AutomaticLoadingCompleted; //Field offset: 0x0
	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	private AsyncOperationHandle<TObject> m_PreviousLoadingOperation; //Field offset: 0x0
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	private AsyncOperationHandle<TObject> <CurrentLoadingOperationHandle>k__BackingField; //Field offset: 0x0

	[Nullable(new IL2CPP_TYPE_U1[] {1, 0})]
	public event ChangeHandler<TObject> AssetChanged
	{
		 add { } //Length: 368
		 remove { } //Length: 96
	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	public internal AsyncOperationHandle<TObject> CurrentLoadingOperationHandle
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		internal set { } //Length: 32
	}

	internal virtual bool ForceSynchronous
	{
		internal get { } //Length: 116
	}

	public bool HasChangeHandler
	{
		 get { } //Length: 16
	}

	public virtual bool WaitForCompletion
	{
		 set { } //Length: 212
	}

	public LocalizedAsset`1() { }

	public void add_AssetChanged(ChangeHandler<TObject> value) { }

	private void AutomaticLoadingCompleted(AsyncOperationHandle<TObject> loadOperation) { }

	internal void ClearLoadingOperation() { }

	private void ClearLoadingOperation(AsyncOperationHandle<TObject> operationHandle) { }

	private void ClearPreviousLoadingOperation() { }

	protected virtual void Finalize() { }

	protected private virtual void ForceUpdate() { }

	[CompilerGenerated]
	public AsyncOperationHandle<TObject> get_CurrentLoadingOperationHandle() { }

	internal virtual bool get_ForceSynchronous() { }

	public bool get_HasChangeHandler() { }

	[NullableContext(1)]
	private void HandleLocaleChange(Locale locale) { }

	[NullableContext(1)]
	private void InvokeChangeHandler(TObject value) { }

	[NullableContext(1)]
	public TObject LoadAsset() { }

	public virtual AsyncOperationHandle<Object> LoadAssetAsObjectAsync() { }

	public virtual AsyncOperationHandle<T> LoadAssetAsync() { }

	public AsyncOperationHandle<TObject> LoadAssetAsync() { }

	public void remove_AssetChanged(ChangeHandler<TObject> value) { }

	protected virtual void Reset() { }

	[CompilerGenerated]
	internal void set_CurrentLoadingOperationHandle(AsyncOperationHandle<TObject> value) { }

	public virtual void set_WaitForCompletion(bool value) { }

	private override void System.IDisposable.Dispose() { }

}

