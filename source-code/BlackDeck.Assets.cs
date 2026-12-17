using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.U2D;

[assembly: AssemblyVersion("0.0.0.0")]
namespace Microsoft.CodeAnalysis
{
	internal sealed class EmbeddedAttribute : Attribute
	{
		public EmbeddedAttribute()
		{
			throw null;
		}
	}
}
namespace System.Runtime.CompilerServices
{
	internal sealed class NullableAttribute : Attribute
	{
		public readonly byte[] NullableFlags;

		public NullableAttribute(byte P_0)
		{
			throw null;
		}

		public NullableAttribute(byte[] P_0)
		{
			throw null;
		}
	}
	internal sealed class NullableContextAttribute : Attribute
	{
		public readonly byte Flag;

		public NullableContextAttribute(byte P_0)
		{
			throw null;
		}
	}
}
internal class UnitySourceGeneratedAssemblyMonoScriptTypes_v1
{
	private struct MonoScriptData
	{
		public byte[] FilePathsData;

		public byte[] TypesData;

		public int TotalTypes;

		public int TotalFiles;

		public bool IsEditorOnly;
	}

	[MethodImpl((MethodImplOptions)256)]
	private static MonoScriptData Get()
	{
		throw null;
	}

	public UnitySourceGeneratedAssemblyMonoScriptTypes_v1()
	{
		throw null;
	}
}
namespace BlackDeck.Assets
{
	public static class AddressableExtensions
	{
	}
	internal class AssetsManager : MonoBehaviour, IAssets, IModule, IModuleInitialize
	{
		private sealed class <GetAllActiveElements>d__65<T> : IEnumerable<T>, IEnumerable, IEnumerator<T>, IEnumerator, IDisposable where T : IPoolElement
		{
			private int <>1__state;

			private T <>2__current;

			private int <>l__initialThreadId;

			public AssetsManager <>4__this;

			private List<IPoolElement>.Enumerator <>7__wrap1;

			T IEnumerator<T>.Current
			{
				get
				{
					throw null;
				}
			}

			object IEnumerator.Current
			{
				get
				{
					throw null;
				}
			}

			public <GetAllActiveElements>d__65(int <>1__state)
			{
				throw null;
			}

			void IDisposable.Dispose()
			{
				throw null;
			}

			private bool MoveNext()
			{
				throw null;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				throw null;
			}

			void IEnumerator.Reset()
			{
				throw null;
			}

			IEnumerator<T> IEnumerable<T>.GetEnumerator()
			{
				throw null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				throw null;
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <InitPoolElementsAsync>d__45 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public AssetsManager <>4__this;

			public CancellationToken token;

			private IPoolElement <element>5__2;

			private int <index>5__3;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <InstantiatePoolElementsAsync>d__43 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public AssetsManager <>4__this;

			public CancellationToken token;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <InstantiatePoolGroupAsync>d__42 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public CancellationToken token;

			public IPoolElement.LoadGroup group;

			public AssetsManager <>4__this;

			private List<AsyncOperationHandle<GameObject>> <asyncOperationHandlers>5__2;

			private UniTask.Awaiter <>u__1;

			private int <i>5__3;

			private AsyncOperationHandle<GameObject> <handler>5__4;

			private PoolConfig <config>5__5;

			private int <j>5__6;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <LoadRemoteAtlas>d__84 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public AssetReferenceT<SpriteAtlas> remoteAtlas;

			public CancellationToken token;

			public AssetsManager <>4__this;

			private AsyncOperationHandle<SpriteAtlas> <loadAtlasAsync>5__2;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <LoadResource>d__72 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<Sprite> <>t__builder;

			public string path;

			public AssetsManager <>4__this;

			private UniTask<UnityEngine.Object>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private static bool _remoteAssetsEnable;

		private List<SpriteAtlas> spriteAtlases;

		private Sprite errorSprite;

		private List<Material> gameMaterials;

		private ConfigDownloadManager downloadManager;

		private IFeatureDownloadManager _featureDownloadManager;

		private Transform poolRoot;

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

		private Action<string> m_OnDownloadComplete;

		private readonly Dictionary<string, SpriteAtlas> _spriteAtlasByNameSprite;

		private readonly Dictionary<string, Sprite> _spriteByName;

		private readonly Dictionary<string, Sprite> _addressableSprites;

		private readonly Dictionary<string, AsyncOperationHandle<Sprite>> _asyncOperationHandles;

		public Sprite ErrorSprite
		{
			get
			{
				throw null;
			}
		}

		public bool RemoteAssetsEnable
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IConfigDownloadManager DownloadManager
		{
			get
			{
				throw null;
			}
		}

		public int Order
		{
			get
			{
				throw null;
			}
		}

		public event Action<string> OnDownloadComplete
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public Material GetMaterials(ConfigEnums.MaterialType type)
		{
			throw null;
		}

		public string GetAvatar(int index)
		{
			throw null;
		}

		public string GetAvatar(string index)
		{
			throw null;
		}

		public void OnInitialize()
		{
			throw null;
		}

		private void Awake()
		{
			throw null;
		}

		public void OnDestroy()
		{
			throw null;
		}

		private bool TryGetPoolConfig(string poolTag, out PoolConfig config)
		{
			throw null;
		}

		private bool TryCreatePoolElement(string poolTag, out IPoolElement poolElement)
		{
			throw null;
		}

		private void InitializeConfigs()
		{
			throw null;
		}

		public UniTask InstantiatePoolGroupAsync(CancellationToken token, IPoolElement.LoadGroup group)
		{
			throw null;
		}

		public UniTask InstantiatePoolElementsAsync(CancellationToken token)
		{
			throw null;
		}

		private bool IsAllComplete(IEnumerable<AsyncOperationHandle<GameObject>> asyncOperationHandlers)
		{
			throw null;
		}

		public UniTask InitPoolElementsAsync(CancellationToken token)
		{
			throw null;
		}

		public IPoolElement Get(string poolTag)
		{
			throw null;
		}

		public T Get<T>(string poolTag) where T : IPoolElement
		{
			throw null;
		}

		public IPoolElement Get(string poolTag, Vector3 position)
		{
			throw null;
		}

		public T Get<T>(string poolTag, Vector3 position) where T : IPoolElement
		{
			throw null;
		}

		public IPoolElement Get(string poolTag, Transform parent)
		{
			throw null;
		}

		public T Get<T>(string poolTag, Transform parent) where T : IPoolElement
		{
			throw null;
		}

		public (T, TF) TryGet<T, TF>(string poolTag, Transform parent) where T : IPoolElement where TF : IPoolElement
		{
			throw null;
		}

		public (T, TF) TryGet<T, TF>(string poolTag, Transform parent, Vector3 localPosition) where T : IPoolElement where TF : IPoolElement
		{
			throw null;
		}

		public IPoolElement Get(string poolTag, Transform parent, Vector3 localPosition)
		{
			throw null;
		}

		public T Get<T>(string poolTag, Transform parent, Vector3 localPosition) where T : IPoolElement
		{
			throw null;
		}

		public IPoolElement Get(string poolTag, Transform parent, Vector3 localPosition, Vector3 localScale)
		{
			throw null;
		}

		public T Get<T>(string poolTag, Transform parent, Vector3 localPosition, Vector3 localScale) where T : IPoolElement
		{
			throw null;
		}

		public IPoolElement Get(string poolTag, Transform parent, Vector3 localPosition, Quaternion quaternion)
		{
			throw null;
		}

		public T Get<T>(string poolTag, Transform parent, Vector3 localPosition, Quaternion quaternion) where T : IPoolElement
		{
			throw null;
		}

		public T GetStatic<T>(string poolTag) where T : MonoBehaviour
		{
			throw null;
		}

		public void Release(IPoolElement poolElement)
		{
			throw null;
		}

		public void Release((IPoolElement, IPoolElement) poolElement)
		{
			throw null;
		}

		public void Release<T>(IList<T> list, bool isClearList = true) where T : IPoolElement
		{
			throw null;
		}

		public void Clear()
		{
			throw null;
		}

		public IEnumerable<T> GetAllActiveElements<T>() where T : IPoolElement
		{
			throw null;
		}

		private Transform GetOrCreatePoolParent(string poolTag)
		{
			throw null;
		}

		private bool TryCreate(string poolTag, out IPoolElement instance)
		{
			throw null;
		}

		private bool TryGetPool(string poolTag, out HashSet<IPoolElement> poolSet)
		{
			throw null;
		}

		public void UnloadResource(string path)
		{
			throw null;
		}

		public UniTask<Sprite> LoadResource(string path)
		{
			throw null;
		}

		public static string GetSpriteName(Sprite sprite)
		{
			throw null;
		}

		private void InitializeSpriteAtlas()
		{
			throw null;
		}

		public Sprite GetSprite(string spriteName)
		{
			throw null;
		}

		public UniTask InitRemoteAtlases(IReadOnlyList<AssetReferenceT<SpriteAtlas>> atlases, CancellationToken token)
		{
			throw null;
		}

		private UniTask LoadRemoteAtlas(AssetReferenceT<SpriteAtlas> remoteAtlas, CancellationToken token)
		{
			throw null;
		}

		private bool TrySpriteFromAddressable(string spriteName, out Sprite sprite)
		{
			throw null;
		}

		private bool TryGetLocalSpriteMock(string key, out Sprite sprite)
		{
			throw null;
		}

		private bool TryLoadAddressableSprite(string spriteName, out Sprite sprite)
		{
			throw null;
		}

		private void ClearAsyncOperation()
		{
			throw null;
		}

		private IResourceLocation GetSpriteLocation(string spriteName)
		{
			throw null;
		}

		public AssetsManager()
		{
			throw null;
		}

		static AssetsManager()
		{
			throw null;
		}
	}
	public class AssetsTools
	{
		public AssetsTools()
		{
			throw null;
		}
	}
	[Serializable]
	public class ConfigDownloadGroup : IConfigDownloadGroup
	{
		private string tag;

		private bool isNotDownload;

		private int priority;

		private int openRank;

		private string language;

		private bool isDynamic;

		private List<AssetReferenceT<SpriteAtlas>> atlases;

		private AssetReferenceT<TMP_SpriteAsset> fontSprite;

		private AssetReferenceT<TMP_FontAsset> font;

		public string Tag
		{
			get
			{
				throw null;
			}
		}

		public bool IsNotDownload
		{
			get
			{
				throw null;
			}
		}

		public int Priority
		{
			get
			{
				throw null;
			}
		}

		public int OpenRank
		{
			get
			{
				throw null;
			}
		}

		public string Language
		{
			get
			{
				throw null;
			}
		}

		public bool IsDynamic
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<AssetReferenceT<SpriteAtlas>> Atlases
		{
			get
			{
				throw null;
			}
		}

		public AssetReferenceT<TMP_SpriteAsset> FontSprite
		{
			get
			{
				throw null;
			}
		}

		public AssetReferenceT<TMP_FontAsset> Font
		{
			get
			{
				throw null;
			}
		}

		public ConfigDownloadGroup(string tag, int priority, int openRank)
		{
			throw null;
		}
	}
	public class ConfigDownloadManager : ScriptableObject, IConfigDownloadManager
	{
		private List<ConfigDownloadGroup> groups;

		private Dictionary<string, int> _tagPriorities;

		public HashSet<string> GetTags(string language)
		{
			throw null;
		}

		public IReadOnlyList<string> GetDynamicTags(string language)
		{
			throw null;
		}

		public IReadOnlyList<string> GetMustAwaitTags(int currentRank, string language)
		{
			throw null;
		}

		public int GetPriority(string tag)
		{
			throw null;
		}

		public (IReadOnlyList<AssetReferenceT<SpriteAtlas>>, AssetReferenceT<TMP_SpriteAsset>, AssetReferenceT<TMP_FontAsset>) GetReferences(string tag)
		{
			throw null;
		}

		public void ReleaseAtlases()
		{
			throw null;
		}

		public ConfigDownloadManager()
		{
			throw null;
		}
	}
	public class PoolConfig : ScriptableObject
	{
		private AssetReferenceGameObject prefabReference;

		private GameObject prefab;

		private string poolTagFallback;

		private int countInPoolOnStart;

		private IPoolElement.LoadGroup group;

		private IPoolElement.RemoteGroup remoteOption;

		public AssetReferenceGameObject PrefabReference
		{
			get
			{
				throw null;
			}
		}

		public GameObject Prefab
		{
			get
			{
				throw null;
			}
		}

		public string PoolTagFallback
		{
			get
			{
				throw null;
			}
		}

		public int CountInPoolOnStart
		{
			get
			{
				throw null;
			}
		}

		public IPoolElement.LoadGroup Group
		{
			get
			{
				throw null;
			}
		}

		public IPoolElement.RemoteGroup RemoteOption
		{
			get
			{
				throw null;
			}
		}

		public PoolConfig()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class PoolPreload
	{
		public string poolTag;

		public MonoBehaviour monoBehaviour;

		public PoolPreload()
		{
			throw null;
		}
	}
	public class RemoteDynamicPoolConfig : ScriptableObject
	{
		private List<PoolConfig> poolConfigs;

		public IReadOnlyList<PoolConfig> PoolConfigs
		{
			get
			{
				throw null;
			}
		}

		public bool TryGetPoolConfig(string poolTag, out PoolConfig poolConfig)
		{
			throw null;
		}

		public void AddConfig(PoolConfig poolConfig)
		{
			throw null;
		}

		public void Reset()
		{
			throw null;
		}

		public RemoteDynamicPoolConfig()
		{
			throw null;
		}
	}
	internal class TextureData : ITextureData
	{
		private Texture2D _texture;

		private Sprite _sprite;

		private readonly bool _isGenerated;

		public Texture2D GetTexture
		{
			get
			{
				throw null;
			}
		}

		public Sprite GetSprite
		{
			get
			{
				throw null;
			}
		}

		public TextureData(Texture2D texture, Sprite sprite)
		{
			throw null;
		}

		public void Destroy()
		{
			throw null;
		}
	}
	internal class ResourceData : IResourceData
	{
		public UnityEngine.Object Object
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int RefCount
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ResourceData(UnityEngine.Object obj, int refCount)
		{
			throw null;
		}
	}
}
