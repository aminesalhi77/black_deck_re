using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks.Sources;
using UnityEngine;
using UnityEngine.Networking;

namespace Cysharp.Threading.Tasks;

public static class UnityAsyncExtensions
{
	public struct AsyncOperationAwaiter(AsyncOperation asyncOperation) : ICriticalNotifyCompletion
	{
		private AsyncOperation asyncOperation = null;

		private Action<AsyncOperation> continuationAction = null;

		public bool IsCompleted => false;

		public void GetResult()
		{
		}

		public void UnsafeOnCompleted(Action continuation)
		{
		}
	}

	private sealed class AsyncOperationConfiguredSource : IUniTaskSource, IValueTaskSource, IPlayerLoopItem, ITaskPoolNode<AsyncOperationConfiguredSource>
	{
		private static TaskPool<AsyncOperationConfiguredSource> pool;

		private AsyncOperationConfiguredSource nextNode;

		private AsyncOperation asyncOperation;

		private IProgress<float> progress;

		private CancellationToken cancellationToken;

		private CancellationTokenRegistration cancellationTokenRegistration;

		private bool cancelImmediately;

		private bool completed;

		private UniTaskCompletionSourceCore<AsyncUnit> core;

		private Action<AsyncOperation> continuationAction;

		public ref AsyncOperationConfiguredSource NextNode
		{
			get
			{
				throw null;
			}
		}

		static AsyncOperationConfiguredSource()
		{
		}

		private AsyncOperationConfiguredSource()
		{
		}

		public static IUniTaskSource Create(AsyncOperation asyncOperation, PlayerLoopTiming timing, IProgress<float> progress, CancellationToken cancellationToken, bool cancelImmediately, out short token)
		{
			token = default;
			return null;
		}

		public void GetResult(short token)
		{
		}

		public UniTaskStatus GetStatus(short token)
		{
			return UniTaskStatus.Pending;
		}

		public UniTaskStatus UnsafeGetStatus()
		{
			return UniTaskStatus.Pending;
		}

		public void OnCompleted(Action<object> continuation, object state, short token)
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		private bool TryReturn()
		{
			return false;
		}

		private void Continuation(AsyncOperation _)
		{
		}
	}

	private sealed class ResourceRequestConfiguredSource : IUniTaskSource<UnityEngine.Object>, IUniTaskSource, IValueTaskSource, IValueTaskSource<UnityEngine.Object>, IPlayerLoopItem, ITaskPoolNode<ResourceRequestConfiguredSource>
	{
		private static TaskPool<ResourceRequestConfiguredSource> pool;

		private ResourceRequestConfiguredSource nextNode;

		private ResourceRequest asyncOperation;

		private IProgress<float> progress;

		private CancellationToken cancellationToken;

		private CancellationTokenRegistration cancellationTokenRegistration;

		private bool cancelImmediately;

		private bool completed;

		private UniTaskCompletionSourceCore<UnityEngine.Object> core;

		private Action<AsyncOperation> continuationAction;

		public ref ResourceRequestConfiguredSource NextNode
		{
			get
			{
				throw null;
			}
		}

		static ResourceRequestConfiguredSource()
		{
		}

		private ResourceRequestConfiguredSource()
		{
		}

		public static IUniTaskSource<UnityEngine.Object> Create(ResourceRequest asyncOperation, PlayerLoopTiming timing, IProgress<float> progress, CancellationToken cancellationToken, bool cancelImmediately, out short token)
		{
			token = default;
			return null;
		}

		public UnityEngine.Object GetResult(short token)
		{
			return null;
		}

		void IUniTaskSource.GetResult(short token)
		{
		}

		public UniTaskStatus GetStatus(short token)
		{
			return UniTaskStatus.Pending;
		}

		public UniTaskStatus UnsafeGetStatus()
		{
			return UniTaskStatus.Pending;
		}

		public void OnCompleted(Action<object> continuation, object state, short token)
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		private bool TryReturn()
		{
			return false;
		}

		private void Continuation(AsyncOperation _)
		{
		}
	}

	private sealed class AssetBundleRequestConfiguredSource : IUniTaskSource<UnityEngine.Object>, IUniTaskSource, IValueTaskSource, IValueTaskSource<UnityEngine.Object>, IPlayerLoopItem, ITaskPoolNode<AssetBundleRequestConfiguredSource>
	{
		private static TaskPool<AssetBundleRequestConfiguredSource> pool;

		private AssetBundleRequestConfiguredSource nextNode;

		private AssetBundleRequest asyncOperation;

		private IProgress<float> progress;

		private CancellationToken cancellationToken;

		private CancellationTokenRegistration cancellationTokenRegistration;

		private bool cancelImmediately;

		private bool completed;

		private UniTaskCompletionSourceCore<UnityEngine.Object> core;

		private Action<AsyncOperation> continuationAction;

		public ref AssetBundleRequestConfiguredSource NextNode
		{
			get
			{
				throw null;
			}
		}

		static AssetBundleRequestConfiguredSource()
		{
		}

		private AssetBundleRequestConfiguredSource()
		{
		}

		public static IUniTaskSource<UnityEngine.Object> Create(AssetBundleRequest asyncOperation, PlayerLoopTiming timing, IProgress<float> progress, CancellationToken cancellationToken, bool cancelImmediately, out short token)
		{
			token = default;
			return null;
		}

		public UnityEngine.Object GetResult(short token)
		{
			return null;
		}

		void IUniTaskSource.GetResult(short token)
		{
		}

		public UniTaskStatus GetStatus(short token)
		{
			return UniTaskStatus.Pending;
		}

		public UniTaskStatus UnsafeGetStatus()
		{
			return UniTaskStatus.Pending;
		}

		public void OnCompleted(Action<object> continuation, object state, short token)
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		private bool TryReturn()
		{
			return false;
		}

		private void Continuation(AsyncOperation _)
		{
		}
	}

	public struct UnityWebRequestAsyncOperationAwaiter(UnityWebRequestAsyncOperation asyncOperation) : ICriticalNotifyCompletion
	{
		private UnityWebRequestAsyncOperation asyncOperation = null;

		private Action<AsyncOperation> continuationAction = null;

		public bool IsCompleted => false;

		public UnityWebRequest GetResult()
		{
			return null;
		}

		public void UnsafeOnCompleted(Action continuation)
		{
		}
	}

	private sealed class UnityWebRequestAsyncOperationConfiguredSource : IUniTaskSource<UnityWebRequest>, IUniTaskSource, IValueTaskSource, IValueTaskSource<UnityWebRequest>, IPlayerLoopItem, ITaskPoolNode<UnityWebRequestAsyncOperationConfiguredSource>
	{
		private static TaskPool<UnityWebRequestAsyncOperationConfiguredSource> pool;

		private UnityWebRequestAsyncOperationConfiguredSource nextNode;

		private UnityWebRequestAsyncOperation asyncOperation;

		private IProgress<float> progress;

		private CancellationToken cancellationToken;

		private CancellationTokenRegistration cancellationTokenRegistration;

		private bool cancelImmediately;

		private bool completed;

		private UniTaskCompletionSourceCore<UnityWebRequest> core;

		private Action<AsyncOperation> continuationAction;

		public ref UnityWebRequestAsyncOperationConfiguredSource NextNode
		{
			get
			{
				throw null;
			}
		}

		static UnityWebRequestAsyncOperationConfiguredSource()
		{
		}

		private UnityWebRequestAsyncOperationConfiguredSource()
		{
		}

		public static IUniTaskSource<UnityWebRequest> Create(UnityWebRequestAsyncOperation asyncOperation, PlayerLoopTiming timing, IProgress<float> progress, CancellationToken cancellationToken, bool cancelImmediately, out short token)
		{
			token = default;
			return null;
		}

		public UnityWebRequest GetResult(short token)
		{
			return null;
		}

		void IUniTaskSource.GetResult(short token)
		{
		}

		public UniTaskStatus GetStatus(short token)
		{
			return UniTaskStatus.Pending;
		}

		public UniTaskStatus UnsafeGetStatus()
		{
			return UniTaskStatus.Pending;
		}

		public void OnCompleted(Action<object> continuation, object state, short token)
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		private bool TryReturn()
		{
			return false;
		}

		private void Continuation(AsyncOperation _)
		{
		}
	}

	public static AsyncOperationAwaiter GetAwaiter(this AsyncOperation asyncOperation)
	{
		return default;
	}

	public static UniTask ToUniTask(this AsyncOperation asyncOperation, IProgress<float> progress = null, PlayerLoopTiming timing = PlayerLoopTiming.Update, CancellationToken cancellationToken = default(CancellationToken), bool cancelImmediately = false)
	{
		return default;
	}

	public static UniTask<UnityEngine.Object> WithCancellation(this ResourceRequest asyncOperation, CancellationToken cancellationToken)
	{
		return default;
	}

	public static UniTask<UnityEngine.Object> ToUniTask(this ResourceRequest asyncOperation, IProgress<float> progress = null, PlayerLoopTiming timing = PlayerLoopTiming.Update, CancellationToken cancellationToken = default(CancellationToken), bool cancelImmediately = false)
	{
		return default;
	}

	public static UniTask<UnityEngine.Object> ToUniTask(this AssetBundleRequest asyncOperation, IProgress<float> progress = null, PlayerLoopTiming timing = PlayerLoopTiming.Update, CancellationToken cancellationToken = default(CancellationToken), bool cancelImmediately = false)
	{
		return default;
	}

	public static UnityWebRequestAsyncOperationAwaiter GetAwaiter(this UnityWebRequestAsyncOperation asyncOperation)
	{
		return default;
	}

	public static UniTask<UnityWebRequest> WithCancellation(this UnityWebRequestAsyncOperation asyncOperation, CancellationToken cancellationToken)
	{
		return default;
	}

	public static UniTask<UnityWebRequest> WithCancellation(this UnityWebRequestAsyncOperation asyncOperation, CancellationToken cancellationToken, bool cancelImmediately)
	{
		return default;
	}

	public static UniTask<UnityWebRequest> ToUniTask(this UnityWebRequestAsyncOperation asyncOperation, IProgress<float> progress = null, PlayerLoopTiming timing = PlayerLoopTiming.Update, CancellationToken cancellationToken = default(CancellationToken), bool cancelImmediately = false)
	{
		return default;
	}
}
