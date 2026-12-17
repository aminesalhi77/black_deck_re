using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.U2D;

namespace BlackDeck.Assets;

internal class AssetsManager : MonoBehaviour, IAssets, IModule, IModuleInitialize
{
	[CompilerGenerated]
	private sealed class _003CGetAllActiveElements_003Ed__65<T> : IEnumerable<T>, IEnumerable, IEnumerator<T>, IEnumerator, IDisposable where T : notnull, IPoolElement
	{
		private int _003C_003E1__state;

		private T _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public AssetsManager _003C_003E4__this;

		private List<IPoolElement>.Enumerator _003C_003E7__wrap1;

		T IEnumerator<T>.Current
		{
			[DebuggerHidden]
			get
			{
				return default;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CGetAllActiveElements_003Ed__65(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<T> IEnumerable<T>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CInitPoolElementsAsync_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AssetsManager _003C_003E4__this;

		public CancellationToken token;

		private IPoolElement _003Celement_003E5__2;

		private int _003Cindex_003E5__3;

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
	private struct _003CInstantiatePoolElementsAsync_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AssetsManager _003C_003E4__this;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CInstantiatePoolGroupAsync_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public IPoolElement.LoadGroup group;

		public AssetsManager _003C_003E4__this;

		private List<AsyncOperationHandle<GameObject>> _003CasyncOperationHandlers_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

		private int _003Ci_003E5__3;

		private AsyncOperationHandle<GameObject> _003Chandler_003E5__4;

		private PoolConfig _003Cconfig_003E5__5;

		private int _003Cj_003E5__6;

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
	private struct _003CLoadRemoteAtlas_003Ed__84 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AssetReferenceT<SpriteAtlas> remoteAtlas;

		public CancellationToken token;

		public AssetsManager _003C_003E4__this;

		private AsyncOperationHandle<SpriteAtlas> _003CloadAtlasAsync_003E5__2;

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
	private struct _003CLoadResource_003Ed__72 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<Sprite> _003C_003Et__builder;

		public string path;

		public AssetsManager _003C_003E4__this;

		private UniTask<UnityEngine.Object>.Awaiter _003C_003Eu__1;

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

	private static bool _remoteAssetsEnable;

	[Header("Atlases")]
	[SerializeField]
	private List<SpriteAtlas> spriteAtlases;

	[SerializeField]
	private Sprite errorSprite;

	[SerializeField]
	[Header("Materials")]
	private List<Material> gameMaterials;

	[SerializeField]
	[Header("DownloadManager")]
	private ConfigDownloadManager downloadManager;

	private IFeatureDownloadManager _featureDownloadManager;

	[SerializeField]
	private Transform poolRoot;

	[SerializeField]
	private bool createNewRootForBigPools;

	private readonly Dictionary<string, HashSet<IPoolElement>> _pool;

	private readonly Dictionary<string, MonoBehaviour> _poolPrefabs;

	private readonly Dictionary<string, Transform> _poolParents;

	private readonly Dictionary<string, int> _createCounters;

	private readonly List<IPoolElement> _localCache;

	private static Dictionary<string, PoolConfig> _configs;

	private const string BuildInPoolConfigTag = "build_in_pool_config";

	private const string RemotePoolConfigKey = "RemoteDynamicPoolConfig";

	private const string PoolPath = "Assets/_GameAssets_/Configurations/Pool";

	private const string LocalPoolPath = "Assets/_GameAssets_/Configurations/Pool/Local";

	private const string StaticPoolPath = "Assets/_GameAssets_/Configurations/Pool/Static";

	private const string DynamicPoolPath = "Assets/_GameAssets_/Configurations/Pool/Dynamic";

	private const string PoolTagsScriptPath = "Assets/_GameAssets_/Scripts/_Assets/Pool/PoolTags.cs";

	private readonly List<AsyncOperationHandle<GameObject>> _objectHandles;

	private AsyncOperationHandle<RemoteDynamicPoolConfig> _remoteConfigHandle;

	private RemoteDynamicPoolConfig _remoteDynamicPoolConfig;

	private readonly Dictionary<string, ResourceData> _cachedResourceByPath;

	private static readonly Dictionary<string, UniTask<UnityEngine.Object>> IsLoadedAssets;

	[CompilerGenerated]
	private Action<string> m_OnDownloadComplete;

	private readonly Dictionary<string, SpriteAtlas> _spriteAtlasByNameSprite;

	private readonly Dictionary<string, Sprite> _spriteByName;

	private readonly Dictionary<string, Sprite> _addressableSprites;

	private readonly Dictionary<string, AsyncOperationHandle<Sprite>> _asyncOperationHandles;

	public Sprite ErrorSprite => null;

	public bool RemoteAssetsEnable
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public IConfigDownloadManager DownloadManager => null;

	public int Order => 0;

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

	public Material GetMaterials(ConfigEnums.MaterialType type)
	{
		return null;
	}

	public string GetAvatar(int index)
	{
		return null;
	}

	public string GetAvatar(string index)
	{
		return null;
	}

	public void OnInitialize()
	{
	}

	private void Awake()
	{
	}

	public void OnDestroy()
	{
	}

	private bool TryGetPoolConfig(string poolTag, out PoolConfig? config)
	{
		config = null;
		return false;
	}

	private bool TryCreatePoolElement(string poolTag, out IPoolElement? poolElement)
	{
		poolElement = null;
		return false;
	}

	private void InitializeConfigs()
	{
	}

	[AsyncStateMachine(typeof(_003CInstantiatePoolGroupAsync_003Ed__42))]
	public UniTask InstantiatePoolGroupAsync(CancellationToken token, IPoolElement.LoadGroup group)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CInstantiatePoolElementsAsync_003Ed__43))]
	public UniTask InstantiatePoolElementsAsync(CancellationToken token)
	{
		return default;
	}

	private bool IsAllComplete(IEnumerable<AsyncOperationHandle<GameObject>> asyncOperationHandlers)
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CInitPoolElementsAsync_003Ed__45))]
	public UniTask InitPoolElementsAsync(CancellationToken token)
	{
		return default;
	}

	public IPoolElement Get(string poolTag)
	{
		return null;
	}

	public T Get<T>(string poolTag) where T : notnull, IPoolElement
	{
		return default;
	}

	public IPoolElement Get(string poolTag, Vector3 position)
	{
		return null;
	}

	public T Get<T>(string poolTag, Vector3 position) where T : notnull, IPoolElement
	{
		return default;
	}

	public IPoolElement Get(string poolTag, Transform parent)
	{
		return null;
	}

	public T Get<T>(string poolTag, Transform parent) where T : notnull, IPoolElement
	{
		return default;
	}

	public (T, TF) TryGet<T, TF>(string poolTag, Transform parent) where T : notnull, IPoolElement where TF : notnull, IPoolElement
	{
		return default;
	}

	public (T, TF) TryGet<T, TF>(string poolTag, Transform parent, Vector3 localPosition) where T : notnull, IPoolElement where TF : notnull, IPoolElement
	{
		return default;
	}

	public IPoolElement Get(string poolTag, Transform parent, Vector3 localPosition)
	{
		return null;
	}

	public T Get<T>(string poolTag, Transform parent, Vector3 localPosition) where T : notnull, IPoolElement
	{
		return default;
	}

	public IPoolElement Get(string poolTag, Transform parent, Vector3 localPosition, Vector3 localScale)
	{
		return null;
	}

	public T Get<T>(string poolTag, Transform parent, Vector3 localPosition, Vector3 localScale) where T : notnull, IPoolElement
	{
		return default;
	}

	public IPoolElement Get(string poolTag, Transform parent, Vector3 localPosition, Quaternion quaternion)
	{
		return null;
	}

	public T Get<T>(string poolTag, Transform parent, Vector3 localPosition, Quaternion quaternion) where T : notnull, IPoolElement
	{
		return default;
	}

	public T GetStatic<T>(string poolTag) where T : notnull, MonoBehaviour
	{
		return null;
	}

	public void Release(IPoolElement poolElement)
	{
	}

	public void Release((IPoolElement? target, IPoolElement? fallback) poolElement)
	{
	}

	public void Release<T>(IList<T> list, bool isClearList = true) where T : notnull, IPoolElement
	{
	}

	public void Clear()
	{
	}

	[IteratorStateMachine(typeof(_003CGetAllActiveElements_003Ed__65<>))]
	public IEnumerable<T> GetAllActiveElements<T>() where T : notnull, IPoolElement
	{
		return null;
	}

	private Transform GetOrCreatePoolParent(string poolTag)
	{
		return null;
	}

	private bool TryCreate(string poolTag, out IPoolElement? instance)
	{
		instance = null;
		return false;
	}

	private bool TryGetPool(string poolTag, out HashSet<IPoolElement>? poolSet)
	{
		poolSet = null;
		return false;
	}

	public void UnloadResource(string path)
	{
	}

	[AsyncStateMachine(typeof(_003CLoadResource_003Ed__72))]
	public UniTask<Sprite> LoadResource(string path)
	{
		return default;
	}

	public static string GetSpriteName(Sprite sprite)
	{
		return null;
	}

	private void InitializeSpriteAtlas()
	{
	}

	public Sprite GetSprite(string spriteName)
	{
		return null;
	}

	public UniTask InitRemoteAtlases(IReadOnlyList<AssetReferenceT<SpriteAtlas>> atlases, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CLoadRemoteAtlas_003Ed__84))]
	private UniTask LoadRemoteAtlas(AssetReferenceT<SpriteAtlas> remoteAtlas, CancellationToken token)
	{
		return default;
	}

	private bool TrySpriteFromAddressable(string spriteName, out Sprite sprite)
	{
		sprite = null;
		return false;
	}

	private bool TryGetLocalSpriteMock(string key, out Sprite sprite)
	{
		sprite = null;
		return false;
	}

	private bool TryLoadAddressableSprite(string spriteName, out Sprite sprite)
	{
		sprite = null;
		return false;
	}

	private void ClearAsyncOperation()
	{
	}

	private IResourceLocation GetSpriteLocation(string spriteName)
	{
		return null;
	}
}
