using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using JetBrains.Annotations;

namespace BlackDeck.Data;

public static class DataUtils
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CCreateFolders_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public string playerId;

		public string sessionId;

		public CancellationToken token;

		private bool _003Cresult_003E5__2;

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
	private struct _003CLoadDataFromFile_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<Collection> _003C_003Et__builder;

		public FileInfo fileInfo;

		public CancellationToken token;

		private Collection _003Cresult_003E5__2;

		private UniTask<Collection?>.Awaiter _003C_003Eu__1;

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
	private struct _003CLoadDataFromFiles_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<Dictionary<string, Collection>> _003C_003Et__builder;

		public CancellationToken token;

		public IReadOnlyDictionary<string, FileInfo> fileInfos;

		private UniTask<Collection[]>.Awaiter _003C_003Eu__1;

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

	private const double MAX_DAYS_OLD = 7.0;

	public static string? PathFolder;

	public static Dictionary<string, string>? PathFiles;

	public static byte[] DataSaveBinary(string group, Version version, object data)
	{
		return null;
	}

	[PublicAPI]
	[Pure]
	public static string DataSave(string group, Version version, object data)
	{
		return null;
	}

	[Pure]
	[PublicAPI]
	public static object DataLoadBinary(string group, string version, byte[] data)
	{
		return null;
	}

	[PublicAPI]
	[Pure]
	public static object DataLoad(string group, Version version, string data)
	{
		return null;
	}

	[Pure]
	public static string DataCardsSave(string version, List<IDataModelCard> cards)
	{
		return null;
	}

	[Pure]
	public static List<DataModelCard> DataCardsLoad(string? version, string data)
	{
		return null;
	}

	[Pure]
	public static List<DataModelCard> DataCardsLoad(NetworkPlayerDeck deck)
	{
		return null;
	}

	public static IEnumerable<string> GetAllLocalFiles(string pathFolder)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CLoadDataFromFiles_003Ed__11))]
	public static UniTask<Dictionary<string, Collection>> LoadDataFromFiles(IReadOnlyDictionary<string, FileInfo> fileInfos, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CLoadDataFromFile_003Ed__12))]
	private static UniTask<Collection> LoadDataFromFile(FileInfo fileInfo, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CCreateFolders_003Ed__13))]
	public static UniTask<bool> CreateFolders(string playerId, string sessionId, CancellationToken token)
	{
		return default;
	}

	public static IReadOnlyList<FileInfo> FilesGetOld(IEnumerable<string> files, IReadOnlyDictionary<string, FileInfo> lastLocalFiles)
	{
		return null;
	}

	public static Dictionary<string, FileInfo> FilesGetLast(IReadOnlyList<string> files)
	{
		return null;
	}

	public static void DeleteAllLocalFiles(string pathFolder)
	{
	}
}
