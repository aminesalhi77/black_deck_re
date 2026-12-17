using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Analytics;
using BlackDeck.UI;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace BlackDeck;

public class Module : MonoBehaviour, IModule
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass193_0
	{
		public bool waitForConfig;

		internal void _003CRemoteConfigUpdate_003Eb__0()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass194_0
	{
		public bool waitForConfig;

		internal void _003CRemoteConfigMigrate_003Eb__0()
		{
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CInitRemoteConfig_003Ed__197 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private SayKitRemoteConfig _003CconfigPrevious_003E5__2;

		private UniTask<SayKitRemoteConfig>.Awaiter _003C_003Eu__1;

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
	private struct _003CInitRemoteConfigCached_003Ed__196 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken cancellationToken;

		private UniTask<SayKitRemoteConfig>.Awaiter _003C_003Eu__1;

		private UniTask.Awaiter _003C_003Eu__2;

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
	private struct _003CInitialize_003Ed__138 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Module _003C_003E4__this;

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
	private struct _003CMigrateRemoteConfig_003Ed__195 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string sourceVersion;

		public CancellationToken cancellationToken;

		private UniTask<SayKitRemoteConfig>.Awaiter _003C_003Eu__1;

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
	private struct _003CObserveLoadingComplete_003Ed__168 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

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
	private struct _003COnApplicationStateChanged_003Ed__162 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool isPause;

		public Module _003C_003E4__this;

		public CancellationToken token;

		private int _003Cindex_003E5__2;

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
	private struct _003COnRemoteConfigUpdated_003Ed__156 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private IFeatureApplication _003CfeatureApplication_003E5__2;

		private UniTask<SayKitRemoteConfig>.Awaiter _003C_003Eu__1;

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
	private struct _003CRemoteConfigMigrate_003Ed__194 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<SayKitRemoteConfig> _003C_003Et__builder;

		public string sourceVersion;

		public CancellationToken cancellationToken;

		private _003C_003Ec__DisplayClass194_0 _003C_003E8__1;

		private Action _003Chandler_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

		private UniTask<SayKitRemoteConfig>.Awaiter _003C_003Eu__2;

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
	private struct _003CRemoteConfigUpdate_003Ed__193 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<SayKitRemoteConfig> _003C_003Et__builder;

		public CancellationToken cancellationToken;

		private _003C_003Ec__DisplayClass193_0 _003C_003E8__1;

		private Action _003Chandler_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

		private UniTask<SayKitRemoteConfig>.Awaiter _003C_003Eu__2;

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
	private struct _003CRestartModules_003Ed__177 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Cysharp.Threading.Tasks.YieldAwaitable.Awaiter _003C_003Eu__1;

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
	private struct _003CTryCheckProfileAsync_003Ed__157 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		private IFeatureApplication _003CfeatureApplication_003E5__2;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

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

	private const string CACHED_CONFIG_KEY = "CACHED_VERSIONS";

	[SerializeField]
	private List<AssetReferenceGameObject> modulesRef;

	private static List<IModule> _modules;

	private static GameObject _gameObject;

	private static CancellationTokenSource _cancellationTokenSource;

	public static ILocalization Localization;

	private static string? _sessionId;

	private static bool isTestMode;

	private static string? _playerIdCached;

	private static string _sessionIdCached;

	private static IDictionary<string, VersionConfig>? _versionsCache;

	private static IDictionary<int, VersionConfig>? _versionsByIdCache;

	private static IReadOnlyList<VersionConfig>? _versions;

	private static readonly List<FieldInfo> Fields;

	[CompilerGenerated]
	private static Action? m_OnInitialized;

	private static bool _isPause;

	[CompilerGenerated]
	private static Action? m_OnLoaded;

	public const BackendType SwitchBackendType = BackendType.Production;

	private bool isResumeInProgress;

	private readonly List<AsyncOperationHandle<GameObject>> _handles;

	private const string _PREFS_LAST_SESSION = "LAST_SESSION";

	public static SayKitRemoteConfig? RemoteConfig;

	private static SayKitRemoteConfig? _cachedRemoteConfig;

	private static float? _timePreviousUpdate;

	[CompilerGenerated]
	private static Action<SayKitRemoteConfig?> m_RemoteConfigUpdated;

	public static CancellationToken Token => default;

	public static IConfig Config { get; private set; }

	public static IRemoteConfigOverwrite RemoteConfigOverwrite { get; private set; }

	public static IFeatureCollection Features { get; private set; }

	public static INetwork Network { get; private set; }

	public static ISound Sound { get; private set; }

	public static IUI UI { get; private set; }

	public static IAssets Assets { get; private set; }

	public static ITMProAddressable TMPAddressable { get; private set; }

	public static IData Data { get; private set; }

	public static ITime Time { get; private set; }

	public static IAnalytics Analytics { get; private set; }

	public static INotification Notification { get; private set; }

	public static bool IsTestMode => false;

	public static string SessionId => null;

	public static int Frame { get; private set; }

	public static string? PlayerId { get; private set; }

	public static string? DeviceId { get; private set; }

	public static string? PlayerIdCached
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public static string SessionIdCached
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[PublicAPI]
	public static ConfigEnums.GameMode GameMode { get; private set; }

	public static int TechGroup { get; private set; }

	public static string Idfa => null;

	public static bool IsBanned { get; private set; }

	public static string? ServerVersion { get; private set; }

	public static IReadOnlyList<VersionConfig>? Versions => null;

	public static bool IsInitialize { get; private set; }

	public static bool IsPause => false;

	public static bool HasFocus { get; private set; }

	public static bool IsLoadingComplete { get; private set; }

	public static int ABGroup => 0;

	public static bool IsCopyDataToStage
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public static BackendType BackendType
	{
		get
		{
			return BackendType.Develop;
		}
		set
		{
		}
	}

	public int Order => 0;

	public static int ConfigIDStart { get; private set; }

	public static int ConfigIDCurrent => 0;

	public static event Action? OnInitialized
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

	public static event Action? OnLoaded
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

	public static event Action<SayKitRemoteConfig?> RemoteConfigUpdated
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

	public static void SetLocalizationProvider(ILocalization localization)
	{
	}

	public static void SetServerVersion(string version)
	{
	}

	public static void SetVersions(List<VersionConfig> versions)
	{
	}

	public static int GetVersionId(string version)
	{
		return 0;
	}

	public static string? GetVersion(int versionId)
	{
		return null;
	}

	public static void SetPlayerId(string playerId, bool isBanned)
	{
	}

	public static void SetDeviceID(string deviceId)
	{
	}

	[PublicAPI]
	public static void SetGameplay(ConfigEnums.GameMode gameMode)
	{
	}

	public static void Reset()
	{
	}

	private void Awake()
	{
	}

	private void Start()
	{
	}

	[AsyncStateMachine(typeof(_003CInitialize_003Ed__138))]
	private UniTask Initialize()
	{
		return default;
	}

	private void OnDestroy()
	{
	}

	public static string GetFullVersion()
	{
		return null;
	}

	public static bool IsSayKitRewardedAvailable(string place)
	{
		return false;
	}

	public static bool IsSayKitRewardedPlacementAvailable(string place)
	{
		return false;
	}

	public static void SayKitShowRewarded(string place, Action<bool> onCloseCallback)
	{
	}

	public static bool IsSayKitInterstitialAvailable(string place)
	{
		return false;
	}

	public static void SayKitShowInterstitial(string place, Action onCloseCallback)
	{
	}

	public static string GetUserCountry()
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003COnRemoteConfigUpdated_003Ed__156))]
	public static UniTask OnRemoteConfigUpdated()
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CTryCheckProfileAsync_003Ed__157))]
	private static UniTask TryCheckProfileAsync(CancellationToken token)
	{
		return default;
	}

	private void Update()
	{
	}

	private void FixedUpdate()
	{
	}

	private void LateUpdate()
	{
	}

	[AsyncStateMachine(typeof(_003COnApplicationStateChanged_003Ed__162))]
	private UniTask OnApplicationStateChanged(bool isPause, CancellationToken token)
	{
		return default;
	}

	private void OnApplicationPause(bool pauseStatus)
	{
	}

	private void OnApplicationFocus(bool hasFocus)
	{
	}

	private void OnApplicationQuit()
	{
	}

	private void InstantiateModules()
	{
	}

	[AsyncStateMachine(typeof(_003CObserveLoadingComplete_003Ed__168))]
	private UniTask ObserveLoadingComplete()
	{
		return default;
	}

	private static void ModuleRegister(IModule module)
	{
	}

	public static void ModuleUnregister(IModule module)
	{
	}

	private static void CreateModules()
	{
	}

	private static void InitializeModules()
	{
	}

	private static void NewSession()
	{
	}

	public static void AntiCheatDetected()
	{
	}

	public static void TokenCancel()
	{
	}

	[AsyncStateMachine(typeof(_003CRestartModules_003Ed__177))]
	public static UniTask RestartModules()
	{
		return default;
	}

	public static void ResumeApplication()
	{
	}

	[AsyncStateMachine(typeof(_003CRemoteConfigUpdate_003Ed__193))]
	private static UniTask<SayKitRemoteConfig> RemoteConfigUpdate(CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CRemoteConfigMigrate_003Ed__194))]
	private static UniTask<SayKitRemoteConfig> RemoteConfigMigrate(string sourceVersion, CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CMigrateRemoteConfig_003Ed__195))]
	public static UniTask MigrateRemoteConfig(string sourceVersion, CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CInitRemoteConfigCached_003Ed__196))]
	public static UniTask InitRemoteConfigCached(CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CInitRemoteConfig_003Ed__197))]
	public static UniTask<bool> InitRemoteConfig()
	{
		return default;
	}

	public static void SetExperimentsDeviceId(string deviceId)
	{
	}
}
