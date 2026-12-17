using System;
using UnityEngine.Localization.Operations;
using UnityEngine.Pool;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace UnityEngine.Localization;

[Serializable]
public class LocalizedAsset<TObject> : LocalizedAssetBase, IDisposable where TObject : Object
{
	public delegate void ChangeHandler(TObject value);

	private class ConvertToObjectOperation : WaitForCurrentOperationAsyncOperationBase<Object>
	{
		public static readonly ObjectPool<ConvertToObjectOperation> Pool;

		private AsyncOperationHandle<TObject> m_Operation;

		public void Init(AsyncOperationHandle<TObject> operation)
		{
		}

		protected override void Execute()
		{
		}

		private void OnCompleted(AsyncOperationHandle<TObject> op)
		{
		}

		protected override void Destroy()
		{
		}
	}

	private CallbackArray<ChangeHandler> m_ChangeHandler;

	private Action<Locale> m_SelectedLocaleChanged;

	private Action<AsyncOperationHandle<TObject>> m_AutomaticLoadingCompleted;

	private AsyncOperationHandle<TObject> m_PreviousLoadingOperation;

	public override bool WaitForCompletion
	{
		set
		{
		}
	}

	internal override bool ForceSynchronous => false;

	public AsyncOperationHandle<TObject> CurrentLoadingOperationHandle { get; internal set; }

	public bool HasChangeHandler => false;

	public event ChangeHandler AssetChanged
	{
		add
		{
		}
		remove
		{
		}
	}

	public AsyncOperationHandle<TObject> LoadAssetAsync()
	{
		return default;
	}

	public override AsyncOperationHandle<T> LoadAssetAsync<T>()
	{
		return default;
	}

	public override AsyncOperationHandle<Object> LoadAssetAsObjectAsync()
	{
		return default;
	}

	public TObject LoadAsset()
	{
		return null;
	}

	protected internal override void ForceUpdate()
	{
	}

	private void HandleLocaleChange(Locale locale)
	{
	}

	private void AutomaticLoadingCompleted(AsyncOperationHandle<TObject> loadOperation)
	{
	}

	private void InvokeChangeHandler(TObject value)
	{
	}

	internal void ClearLoadingOperation()
	{
	}

	private void ClearPreviousLoadingOperation()
	{
	}

	private void ClearLoadingOperation(AsyncOperationHandle<TObject> operationHandle)
	{
	}

	protected override void Reset()
	{
	}

	~LocalizedAsset()
	{
	}

	void IDisposable.Dispose()
	{
	}
}
