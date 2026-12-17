using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine.AddressableAssets;
using UnityEngine.Networking;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.U2D;

namespace BlackDeck.Features;

public class FeatureDownloadManager : FeatureBase, IFeatureDownloadManager, IFeature
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CDownloadCompleteGroup_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureDownloadManager _003C_003E4__this;

		public string tag;

		public CancellationToken token;

		private (IReadOnlyList<AssetReferenceT<SpriteAtlas>>? atlasses, AssetReferenceT<TMP_SpriteAsset>? fontSprite, AssetReferenceT<TMP_FontAsset>? font) _003Creferences_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CProcessQueue_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureDownloadManager _003C_003E4__this;

		public CancellationToken token;

		private int _003Cpriority_003E5__2;

		private string _003Ctag_003E5__3;

		private UniTask.Awaiter _003C_003Eu__1;

		private UniTask<bool>.Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CStartDownload_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureDownloadManager _003C_003E4__this;

		public CancellationToken token;

		private string _003Clanguage_003E5__2;

		private IReadOnlyList<string> _003CdynamicTags_003E5__3;

		private HashSet<string>.Enumerator _003C_003E7__wrap3;

		private string _003Ctag_003E5__5;

		private UniTask.Awaiter _003C_003Eu__1;

		private IEnumerator<string> _003C_003E7__wrap5;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CTryDownloadWithRetries_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public string tag;

		public FeatureDownloadManager _003C_003E4__this;

		public CancellationToken token;

		private int _003CmaxRetries_003E5__2;

		private int _003Cattempt_003E5__3;

		private AsyncOperationHandle _003Chandle_003E5__4;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CWaitForDownloadGroup_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureDownloadManager _003C_003E4__this;

		public string tag;

		public CancellationToken token;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private readonly SortedDictionary<int, Queue<string>> _queue;

	private readonly HashSet<string> _inProgress;

	private readonly List<AsyncOperationHandle> _asyncOperationHandles;

	private HashSet<string> _tags;

	private Dictionary<string, string>? _addressToLabels;

	private IFeatureConfigBundleLoader _featureConfigBundleLoader;

	private IConfigDownloadManager _downloadManagerConfig;

	private IConfig _config;

	private ILocalization _localization;

	private bool _isDontWait;

	private const string LocalTag = "LocalGraphics";

	private const string SaveTimeKey = "SaveTime_";

	[CompilerGenerated]
	private Action<string> m_OnDownloadComplete;

	public event Action<string> OnDownloadComplete
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public override void OnInitialized()
	{
	}

	public override void OnDispose()
	{
	}

	[AsyncStateMachine(typeof(_003CStartDownload_003Ed__17))]
	public UniTask StartDownload(CancellationToken token)
	{
		return default;
	}

	public void BoostPriority(string tag)
	{
	}

	private void InitAddressToLabels()
	{
	}

	public string GetTag(string spriteName)
	{
		return null;
	}

	public bool IsDownloadGroup(string tag)
	{
		return false;
	}

	private bool IsNeedClear(string tag)
	{
		return false;
	}

	private void Enqueue(string tag, int? priority = null)
	{
	}

	[AsyncStateMachine(typeof(_003CProcessQueue_003Ed__24))]
	private UniTask ProcessQueue(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CTryDownloadWithRetries_003Ed__25))]
	private UniTask<bool> TryDownloadWithRetries(string tag, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CDownloadCompleteGroup_003Ed__26))]
	private UniTask DownloadCompleteGroup(string tag, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CWaitForDownloadGroup_003Ed__27))]
	private UniTask WaitForDownloadGroup(string tag, CancellationToken token)
	{
		return default;
	}

	private void EditWebRequestURL(UnityWebRequest request)
	{
	}
}
