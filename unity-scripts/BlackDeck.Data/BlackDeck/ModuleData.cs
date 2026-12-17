using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Data;
using BlackDeck.Network;
using CodeStage.AntiCheat.ObscuredTypes;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Sentry;

namespace BlackDeck;

public class ModuleData : IData, IModule, IDataRequestContext, IDataContext, IModuleInitialize
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass121_0
	{
		public int rank;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass125_0
	{
		public bool needProcessInfo;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass126_0
	{
		public bool wasPassPurchased;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass127_0
	{
		public int rank;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass128_0
	{
		public ulong equipmentCounter;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass129_0
	{
		public DataRootModelMainBefore mainModelBefore;

		public DataRootModelInfoBefore infoModelBefore;

		public DataRootModelOffersBefore offersModelBefore;

		public DataRootModelLevelsBefore levelsModelBefore;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass131_0
	{
		public Dictionary<string, Collection> result;

		public Version versionFrom;

		public Version versionTo;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass55_0
	{
		public HashSet<string> usedFilesHashSet;

		internal bool _003CCleanupCollections_003Eb__0(string x)
		{
			return false;
		}

		internal bool _003CCleanupCollections_003Eb__1(string x)
		{
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass90_0
	{
		public ModuleData _003C_003E4__this;

		public List<DataOperation> operations;

		public int antiChatState;

		public Dictionary<string, ulong> rawRevisions;

		public NetworkRequestBase2<NetworkResultProfileSync> requestCheck;

		internal NetworkEventType _003CSyncData_003Eb__3()
		{
			return NetworkEventType.WaitShow;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CCleanupCollections_003Ed__55 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IEnumerable<string> usedFiles;

		public IReadOnlyList<string> allFiles;

		private _003C_003Ec__DisplayClass55_0 _003C_003E8__1;

		private Cysharp.Threading.Tasks.YieldAwaitable.Awaiter _003C_003Eu__1;

		private SwitchToThreadPoolAwaitable.Awaiter _003C_003Eu__2;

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
	private struct _003CCollectionsCreate_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IGameRandom random;

		public IGameTime time;

		public ModuleData _003C_003E4__this;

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
	private struct _003CCollectionsFetch_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public IReadOnlyDictionary<string, string> data;

		public ModuleData _003C_003E4__this;

		public CancellationToken cancellationToken;

		private IEnumerator<KeyValuePair<string, string>> _003C_003E7__wrap1;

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
	private struct _003CCollectionsLoad_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ModuleData _003C_003E4__this;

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
	private struct _003CCollectionsMigrate_003Ed__117 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ModuleData _003C_003E4__this;

		public CancellationToken cancellationToken;

		private List<VersionConfig> _003CmigrateVersions_003E5__2;

		private int _003Cindex_003E5__3;

		private UniTask<Dictionary<string, Collection>>.Awaiter _003C_003Eu__1;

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
	private struct _003CCollectionsMigrateV1203ToV1210_003Ed__120 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<Dictionary<string, Collection>> _003C_003Et__builder;

		public Dictionary<string, Collection> source;

		public Version versionTo;

		public Version versionFrom;

		private Dictionary<string, Collection> _003Cresult_003E5__2;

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
	private struct _003CCollectionsMigrateV1211ToV1220_003Ed__121 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<Dictionary<string, Collection>> _003C_003Et__builder;

		public Dictionary<string, Collection> source;

		public Version versionTo;

		public Version versionFrom;

		private _003C_003Ec__DisplayClass121_0 _003C_003E8__1;

		private Dictionary<string, Collection> _003Cresult_003E5__2;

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
	private struct _003CCollectionsMigrateV1220ToV1230_003Ed__122 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<Dictionary<string, Collection>> _003C_003Et__builder;

		public Dictionary<string, Collection> source;

		public Version versionTo;

		public Version versionFrom;

		private Dictionary<string, Collection> _003Cresult_003E5__2;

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
	private struct _003CCollectionsMigrateV1253ToV1254_003Ed__123 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<Dictionary<string, Collection>> _003C_003Et__builder;

		public Dictionary<string, Collection> source;

		public Version versionTo;

		public Version versionFrom;

		private Dictionary<string, Collection> _003Cresult_003E5__2;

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
	private struct _003CCollectionsMigrateV1262ToV1270_003Ed__124 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<Dictionary<string, Collection>> _003C_003Et__builder;

		public Dictionary<string, Collection> source;

		public Version versionTo;

		public Version versionFrom;

		private Dictionary<string, Collection> _003Cresult_003E5__2;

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
	private struct _003CCollectionsMigrateV1280ToV1281_003Ed__125 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<Dictionary<string, Collection>> _003C_003Et__builder;

		public Dictionary<string, Collection> source;

		public Version versionTo;

		public Version versionFrom;

		private _003C_003Ec__DisplayClass125_0 _003C_003E8__1;

		private Dictionary<string, Collection> _003Cresult_003E5__2;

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
	private struct _003CCollectionsMigrateV1306ToV1307_003Ed__126 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<Dictionary<string, Collection>> _003C_003Et__builder;

		public Dictionary<string, Collection> source;

		public Version versionTo;

		public Version versionFrom;

		private _003C_003Ec__DisplayClass126_0 _003C_003E8__1;

		private Dictionary<string, Collection> _003Cresult_003E5__2;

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
	private struct _003CCollectionsMigrateV1307ToV1308_003Ed__127 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<Dictionary<string, Collection>> _003C_003Et__builder;

		public Dictionary<string, Collection> source;

		public Version versionTo;

		public Version versionFrom;

		private _003C_003Ec__DisplayClass127_0 _003C_003E8__1;

		private Dictionary<string, Collection> _003Cresult_003E5__2;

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
	private struct _003CCollectionsMigrateV1330ToV1334_003Ed__128 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<Dictionary<string, Collection>> _003C_003Et__builder;

		public Dictionary<string, Collection> source;

		public Version versionTo;

		public Version versionFrom;

		private _003C_003Ec__DisplayClass128_0 _003C_003E8__1;

		private Dictionary<string, Collection> _003Cresult_003E5__2;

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
	private struct _003CCollectionsMigrateV1334ToV1335_003Ed__129 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<Dictionary<string, Collection>> _003C_003Et__builder;

		public Dictionary<string, Collection> source;

		public Version versionTo;

		public Version versionFrom;

		private _003C_003Ec__DisplayClass129_0 _003C_003E8__1;

		private Dictionary<string, Collection> _003Cresult_003E5__2;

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
	private struct _003CCollectionsMigrateV1335ToV1336_003Ed__130 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<Dictionary<string, Collection>> _003C_003Et__builder;

		public Dictionary<string, Collection> source;

		public Version versionTo;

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
	private struct _003CCollectionsMigrateV1337ToV1340_003Ed__131 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<Dictionary<string, Collection>> _003C_003Et__builder;

		public Version versionFrom;

		public Version versionTo;

		public Dictionary<string, Collection> source;

		private _003C_003Ec__DisplayClass131_0 _003C_003E8__1;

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
	private struct _003CCollectionsMigrateV1347ToV1350_003Ed__132 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<Dictionary<string, Collection>> _003C_003Et__builder;

		public Dictionary<string, Collection> source;

		public Version versionTo;

		public Version versionFrom;

		private Dictionary<string, Collection> _003Cresult_003E5__2;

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
	private struct _003CCollectionsRead_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ModuleData _003C_003E4__this;

		public string playerId;

		public string sessionId;

		public CancellationToken cancellationToken;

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
	private struct _003CHandleRequest_003Ed__93<T> : IAsyncStateMachine where T : class, IDataRequest
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ModuleData _003C_003E4__this;

		public T request;

		public CancellationToken token;

		private string _003CoperationId_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

		private UniTask<HashSet<string>>.Awaiter _003C_003Eu__2;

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
	private struct _003CHandleRequestsLoop_003Ed__92 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ModuleData _003C_003E4__this;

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
	private struct _003CHandleSyncAvatarAndName_003Ed__86 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ModuleData _003C_003E4__this;

		public CancellationToken token;

		private UniTask.Awaiter _003C_003Eu__1;

		private UniTask<DataRequestChangePlayerName>.Awaiter _003C_003Eu__2;

		private UniTask<NetworkRequestBase2<NetworkResultEmpty>>.Awaiter _003C_003Eu__3;

		private UniTask<DataRequestChangeAvatarIndex>.Awaiter _003C_003Eu__4;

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
	private struct _003CHandleSyncData_003Ed__89 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ModuleData _003C_003E4__this;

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
	private struct _003COnLoad_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string playerId;

		public ModuleData _003C_003E4__this;

		public CancellationToken cancellationToken;

		public Dictionary<string, string> collections;

		public IGameTime gameTime;

		private bool _003CisNeedMigrate_003E5__2;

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
	private struct _003COnLoadLocal_003Ed__54 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ModuleData _003C_003E4__this;

		public CancellationToken cancellationToken;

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
	private struct _003CProcessCollection_003Ed__118<TDataRoot> : IAsyncStateMachine where TDataRoot : class
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Dictionary<string, Collection> source;

		public string collectionId;

		public Version versionFrom;

		public Version versionTo;

		public Func<TDataRoot, UniTask> process;

		public Dictionary<string, Collection> result;

		private Collection _003Ccollection_003E5__2;

		private DataCollectionSerializer _003Cserializer_003E5__3;

		private TDataRoot _003Cdata_003E5__4;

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
	private struct _003CProcessHandler_003Ed__103<T> : IAsyncStateMachine where T : class, IDataRequest
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public T request;

		public IDataRequest parent;

		public ModuleData _003C_003E4__this;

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
	private struct _003CReadLocalCollections_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string playerId;

		public string sessionId;

		public CancellationToken cancellationToken;

		public ModuleData _003C_003E4__this;

		private List<string> _003Cfiles_003E5__2;

		private Dictionary<string, FileInfo> _003Cinfos_003E5__3;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private UniTask<Dictionary<string, Collection>>.Awaiter _003C_003Eu__2;

		private Dictionary<string, Collection>.Enumerator _003C_003E7__wrap3;

		private UniTask.Awaiter _003C_003Eu__3;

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
	private struct _003CRequest_003Ed__84<T> : IAsyncStateMachine where T : class, IDataRequest
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<T> _003C_003Et__builder;

		public T request;

		public ModuleData _003C_003E4__this;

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
	private struct _003CSyncData_003Ed__90 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ModuleData _003C_003E4__this;

		public CancellationToken token;

		private _003C_003Ec__DisplayClass90_0 _003C_003E8__1;

		private UniTask.Awaiter _003C_003Eu__1;

		private UniTask<NetworkRequestBase2<NetworkResultProfileSync>>.Awaiter _003C_003Eu__2;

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
	private struct _003CTryCollectionsChangesCheck_003Ed__96 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<HashSet<string>> _003C_003Et__builder;

		public ModuleData _003C_003E4__this;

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
	private struct _003CTryCollectionsSave_003Ed__97 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ModuleData _003C_003E4__this;

		public CancellationToken token;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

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
	private struct _003CTryInvokeHandler_003Ed__102<T> : IAsyncStateMachine where T : class, IDataRequest
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IDataRequestHandler handler;

		public T request;

		public ModuleData _003C_003E4__this;

		public CancellationToken token;

		public IDataRequest parent;

		private ITransactionTracer _003Ctracer_003E5__2;

		private T _003C_003E7__wrap2;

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

	private static readonly ILogger? Logger;

	private readonly DataPlayer _playerData;

	private CollectionManifest _localDataManifest;

	internal TimeSpan TimeDelta;

	private IFeatureApplication? _featureApplication;

	private DataFeaturePlayer? _dataFeaturePlayer;

	private IFeatureLiveOps? _featureLiveOps;

	private IFeatureGuilds? _featureGuilds;

	private readonly Dictionary<(Version, Version), Func<Dictionary<string, Collection>, Version, Version, CancellationToken, UniTask<Dictionary<string, Collection>>>> _customMigrations;

	private readonly Dictionary<string, ObscuredLong> _resourcesBefore;

	private readonly Dictionary<string, ObscuredLong> _resourcesAfter;

	private readonly List<List<DataOperation>> _operations;

	private static readonly EnumStringMap<ConfigEnums.ResourceType> ResourceTypeHelper;

	private readonly Dictionary<Type, IDataFeature> _dataFeatures;

	private readonly Dictionary<Type, IDataRequestHandler> _requestHandlers;

	private readonly Queue<IDataRequest> _requestQueue;

	private readonly HashSet<string> _collectionsToSend;

	private Dictionary<string, int> _previousLiveOps;

	private DateTime _syncAvatarAndNameNextTime;

	private const float AVATAR_AND_NAME_SYNC_DELAY = 30f;

	private bool _isDataSyncProcess;

	private bool _saveEnable;

	private IDataRequest? _activeRequest;

	public ICreateManager CreateManager { get; }

	IDataPlayer IData.PlayerData => null;

	public bool IsLoadFromCache { get; private set; }

	public bool IsLoad { get; private set; }

	public string PlayerId => null;

	public long PlayerTimeCreate => 0L;

	TimeSpan IData.TimeDelta => default;

	DataPlayer IDataContext.PlayerData => null;

	IConfig IDataContext.Config => null;

	IDataAnalytics IDataContext.Analytics => null;

	public int Order => 0;

	public IDataRequest? ActiveRequest
	{
		get
		{
			return null;
		}
		private set
		{
		}
	}

	public bool IsFoilMigration1295 { get; private set; }

	public Version? VersionMigrate
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public void Reset()
	{
	}

	public bool IsHasData(CollectionType collectionType)
	{
		return false;
	}

	public bool IsNeedCreate(CollectionType collectionType)
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CCollectionsRead_003Ed__11))]
	public UniTask CollectionsRead(string playerId, string sessionId, CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CReadLocalCollections_003Ed__12))]
	public UniTask ReadLocalCollections(string playerId, string sessionId, CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CCollectionsFetch_003Ed__13))]
	public UniTask<bool> CollectionsFetch(IReadOnlyDictionary<string, string> data, CancellationToken cancellationToken)
	{
		return default;
	}

	public UniTask CollectionsCreate(CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CCollectionsCreate_003Ed__15))]
	public UniTask CollectionsCreate(CancellationToken cancellationToken, IGameTime time, IGameRandom random)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CCollectionsLoad_003Ed__16))]
	public UniTask CollectionsLoad(CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003COnLoad_003Ed__25))]
	public UniTask OnLoad(string playerId, Dictionary<string, string> collections, IGameTime gameTime, CancellationToken cancellationToken)
	{
		return default;
	}

	public void StartLoops()
	{
	}

	public IReadOnlyDictionary<string, ulong> CollectionsGetRevisions(CollectionType collectionType)
	{
		return null;
	}

	public IReadOnlyDictionary<string, string> CollectionsGetJson(CollectionType collectionType)
	{
		return null;
	}

	public IReadOnlyDictionary<string, ulong> CollectionsLocalRevisions()
	{
		return null;
	}

	public IReadOnlyDictionary<string, string> CollectionsLocalVersions()
	{
		return null;
	}

	void IData.UpdateTimeDelta(NetworkBackendResult result)
	{
	}

	public void OnInitialize()
	{
	}

	[AsyncStateMachine(typeof(_003COnLoadLocal_003Ed__54))]
	public UniTask OnLoadLocal(CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CCleanupCollections_003Ed__55))]
	private UniTask CleanupCollections(IReadOnlyList<string> allFiles, IEnumerable<string> usedFiles)
	{
		return default;
	}

	private static int GetUsedEssence(IConfig config, DataPlayer player)
	{
		return 0;
	}

	private static int GetAllCards(DataPlayer player)
	{
		return 0;
	}

	private static int GetCards(DataPlayer player, ConfigEnums.RarityType rarityType)
	{
		return 0;
	}

	private static int GetAllEquipment(DataPlayer player)
	{
		return 0;
	}

	private static int GetEquipment(DataPlayer player, EquipmentRarity rarityType)
	{
		return 0;
	}

	private static int GetShardCount(DataPlayer player, string cardId)
	{
		return 0;
	}

	private static int GetGodsShardCount(DataPlayer player, string cardId)
	{
		return 0;
	}

	private static void CollectResources(IConfig config, DataPlayer player, Dictionary<string, ObscuredLong> resources)
	{
	}

	private void OperationBegan()
	{
	}

	private DataOperation OperationComplete(string operationId)
	{
		return null;
	}

	private void OperationsClear(List<DataOperation> operations)
	{
	}

	private List<DataOperation> OperationsGet()
	{
		return null;
	}

	private void InitFeatures()
	{
	}

	public T GetFeature<T>() where T : notnull, IDataFeature
	{
		return default;
	}

	public void SaveEnable(bool isEnable)
	{
	}

	[AsyncStateMachine(typeof(_003CRequest_003Ed__84<>))]
	public UniTask<T> Request<T>(T request, CancellationToken token) where T : class, IDataRequest
	{
		return default;
	}

	private void InitHandlers()
	{
	}

	[AsyncStateMachine(typeof(_003CHandleSyncAvatarAndName_003Ed__86))]
	private UniTask HandleSyncAvatarAndName(CancellationToken token)
	{
		return default;
	}

	private void SetSyncAvatarAndNameNextTime()
	{
	}

	private void AddAllCollectionsToSync()
	{
	}

	[AsyncStateMachine(typeof(_003CHandleSyncData_003Ed__89))]
	private UniTask HandleSyncData(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CSyncData_003Ed__90))]
	private UniTask SyncData(CancellationToken token)
	{
		return default;
	}

	private IReadOnlyDictionary<string, int> GetChangedLiveOps()
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CHandleRequestsLoop_003Ed__92))]
	private UniTask HandleRequestsLoop(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CHandleRequest_003Ed__93<>))]
	private UniTask HandleRequest<T>(T request, CancellationToken token) where T : class, IDataRequest
	{
		return default;
	}

	private static bool Diff(string dataOld, string dataNew)
	{
		return false;
	}

	private static bool Diff(byte[] arr0, byte[] arr1)
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CTryCollectionsChangesCheck_003Ed__96))]
	public UniTask<HashSet<string>> TryCollectionsChangesCheck()
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CTryCollectionsSave_003Ed__97))]
	public UniTask TryCollectionsSave(CancellationToken token)
	{
		return default;
	}

	public void PrepareCollectionsCopyToStage(IGameRandom random, IGameTime time)
	{
	}

	private void DispatchEvents(IDataRequest request)
	{
	}

	private void OnComplete(IDataRequest request)
	{
	}

	private IDataRequestHandler TryGetHandler<T>(T request) where T : notnull, IDataRequest
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CTryInvokeHandler_003Ed__102<>))]
	private UniTask TryInvokeHandler<T>(T request, IDataRequest? parent, IDataRequestHandler handler, CancellationToken token) where T : class, IDataRequest
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CProcessHandler_003Ed__103<>))]
	public UniTask ProcessHandler<T>(T request, IDataRequest? parent, CancellationToken token) where T : class, IDataRequest
	{
		return default;
	}

	private void UpdateRevisionInfoForAnalytics(string collectionId)
	{
	}

	public bool IsNeedMigrate(CollectionType collectionType)
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CCollectionsMigrate_003Ed__117))]
	public UniTask<bool> CollectionsMigrate(CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CProcessCollection_003Ed__118<>))]
	private static UniTask ProcessCollection<TDataRoot>(Dictionary<string, Collection> source, Dictionary<string, Collection> result, string collectionId, Version versionFrom, Version versionTo, Func<TDataRoot, UniTask> process) where TDataRoot : class
	{
		return default;
	}

	private void ConvertToRawJson(Collection collection)
	{
	}

	[AsyncStateMachine(typeof(_003CCollectionsMigrateV1203ToV1210_003Ed__120))]
	private UniTask<Dictionary<string, Collection>> CollectionsMigrateV1203ToV1210(Dictionary<string, Collection> source, Version versionFrom, Version versionTo, CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CCollectionsMigrateV1211ToV1220_003Ed__121))]
	private UniTask<Dictionary<string, Collection>> CollectionsMigrateV1211ToV1220(Dictionary<string, Collection> source, Version versionFrom, Version versionTo, CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CCollectionsMigrateV1220ToV1230_003Ed__122))]
	private UniTask<Dictionary<string, Collection>> CollectionsMigrateV1220ToV1230(Dictionary<string, Collection> source, Version versionFrom, Version versionTo, CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CCollectionsMigrateV1253ToV1254_003Ed__123))]
	private UniTask<Dictionary<string, Collection>> CollectionsMigrateV1253ToV1254(Dictionary<string, Collection> source, Version versionFrom, Version versionTo, CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CCollectionsMigrateV1262ToV1270_003Ed__124))]
	private UniTask<Dictionary<string, Collection>> CollectionsMigrateV1262ToV1270(Dictionary<string, Collection> source, Version versionFrom, Version versionTo, CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CCollectionsMigrateV1280ToV1281_003Ed__125))]
	private UniTask<Dictionary<string, Collection>> CollectionsMigrateV1280ToV1281(Dictionary<string, Collection> source, Version versionFrom, Version versionTo, CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CCollectionsMigrateV1306ToV1307_003Ed__126))]
	private UniTask<Dictionary<string, Collection>> CollectionsMigrateV1306ToV1307(Dictionary<string, Collection> source, Version versionFrom, Version versionTo, CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CCollectionsMigrateV1307ToV1308_003Ed__127))]
	private UniTask<Dictionary<string, Collection>> CollectionsMigrateV1307ToV1308(Dictionary<string, Collection> source, Version versionFrom, Version versionTo, CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CCollectionsMigrateV1330ToV1334_003Ed__128))]
	private UniTask<Dictionary<string, Collection>> CollectionsMigrateV1330ToV1334(Dictionary<string, Collection> source, Version versionFrom, Version versionTo, CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CCollectionsMigrateV1334ToV1335_003Ed__129))]
	private UniTask<Dictionary<string, Collection>> CollectionsMigrateV1334ToV1335(Dictionary<string, Collection> source, Version versionFrom, Version versionTo, CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CCollectionsMigrateV1335ToV1336_003Ed__130))]
	private UniTask<Dictionary<string, Collection>> CollectionsMigrateV1335ToV1336(Dictionary<string, Collection> source, Version versionFrom, Version versionTo, CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CCollectionsMigrateV1337ToV1340_003Ed__131))]
	private UniTask<Dictionary<string, Collection>> CollectionsMigrateV1337ToV1340(Dictionary<string, Collection> source, Version versionFrom, Version versionTo, CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CCollectionsMigrateV1347ToV1350_003Ed__132))]
	private UniTask<Dictionary<string, Collection>> CollectionsMigrateV1347ToV1350(Dictionary<string, Collection> source, Version versionFrom, Version versionTo, CancellationToken cancellationToken)
	{
		return default;
	}

	private static Dictionary<string, Collection> CopyData(IReadOnlyDictionary<string, Collection> collectionsSource, Version overrideVersion = null)
	{
		return null;
	}
}
