using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Features;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;
using UnityEngine.Networking;

namespace BlackDeck.Feature;

public class FeatureConfigBundleLoader : FeatureBase, IFeatureConfigBundleLoader, IFeature
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CDownloadOrLoadFromCacheBundles_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<AssetBundle> _003C_003Et__builder;

		public Bundle bundleInfo;

		public CancellationToken cancellationToken;

		private string _003CbundleName_003E5__2;

		private CachedAssetBundle _003CcachedAssetBundle_003E5__3;

		private int _003Ccount_003E5__4;

		private string _003Curl_003E5__5;

		private Exception _003Cexception_003E5__6;

		private float _003Ctime_003E5__7;

		private UniTask.Awaiter _003C_003Eu__1;

		private object _003C_003E7__wrap7;

		private int _003C_003E7__wrap8;

		private UnityWebRequest _003Crequest_003E5__10;

		private UniTask<UnityWebRequest>.Awaiter _003C_003Eu__2;

		private KeyValuePair<string, AssetBundle> _003CcachedBundlesByUrlPair_003E5__11;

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
	private struct _003COnLoad_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BundlesConfig config;

		public int group;

		public FeatureConfigBundleLoader _003C_003E4__this;

		public CancellationToken cancellationToken;

		private UnityEngine.Object _003CglobalConfig_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

		private UniTask<AssetBundle>.Awaiter _003C_003Eu__2;

		private UniTask<UnityEngine.Object>.Awaiter _003C_003Eu__3;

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
	private struct _003COnLoadFromCache_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureConfigBundleLoader _003C_003E4__this;

		public CancellationToken cancellationToken;

		private UniTask.Awaiter _003C_003Eu__1;

		private UnityEngine.Object _003CglobalConfig_003E5__2;

		private UniTask<AssetBundle>.Awaiter _003C_003Eu__2;

		private UniTask<UnityEngine.Object>.Awaiter _003C_003Eu__3;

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

	private static ILogger? _logger;

	private const string _KEY_PREVIOUS_BUNDLES = "previous_bundes";

	private const string _KEY_PREVIOUS_GROUP = "previous_group";

	private Bundle? _loadBundleInfo;

	private Bundle? _realBundleInfo;

	private AssetBundle? _bundle;

	private bool _isLoad;

	private static readonly HashSet<string> CachedStarted;

	private static readonly Dictionary<string, AssetBundle> CachedBundlesByUrl;

	private static readonly Dictionary<string, AssetBundle> CachedBundlesByDistributor;

	public string StartBundleName => null;

	public string BundlePath { get; private set; }

	public string AddressableBundlesUrl { get; private set; }

	public bool IsLoadFromCache { get; private set; }

	[AsyncStateMachine(typeof(_003COnLoadFromCache_003Ed__24))]
	public UniTask OnLoadFromCache(CancellationToken cancellationToken)
	{
		return default;
	}

	public void ClearCache()
	{
	}

	[AsyncStateMachine(typeof(_003COnLoad_003Ed__26))]
	public UniTask<bool> OnLoad(BundlesConfig config, int group, CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CDownloadOrLoadFromCacheBundles_003Ed__27))]
	private static UniTask<AssetBundle> DownloadOrLoadFromCacheBundles(Bundle bundleInfo, CancellationToken cancellationToken)
	{
		return default;
	}

	private string GetAddressableUrl(string bundleName)
	{
		return null;
	}

	private bool IsLoad()
	{
		return false;
	}
}
