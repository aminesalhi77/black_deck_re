using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Data;

public static class DataRequestTestUtils
{
	[Serializable]
	private class RequestResultHashData
	{
		public int Index;

		public string TypeName;

		public string TypeAssembly;

		public string Request;

		public Dictionary<string, string> CollectionsJson;
	}

	[Serializable]
	private class CollectionsData
	{
		public Dictionary<string, string> CollectionsJson;
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CLoadCollections_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<Dictionary<string, string>> _003C_003Et__builder;

		public IReadOnlyDictionary<string, Collection> localCollections;

		private TaskAwaiter<string> _003C_003Eu__1;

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
	private struct _003CLoadRequests_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<List<(IDataRequest request, Dictionary<string, string> collectionsJson)>> _003C_003Et__builder;

		private List<RequestResultHashData> _003CrequestsData_003E5__2;

		private string[] _003C_003E7__wrap2;

		private int _003C_003E7__wrap3;

		private string _003CfilePath_003E5__5;

		private TaskAwaiter<string> _003C_003Eu__1;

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
	private struct _003CSaveRequestResult_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IDataRequest request;

		public IReadOnlyDictionary<string, Collection> collections;

		private TaskAwaiter _003C_003Eu__1;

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

	private static readonly string PathApplication;

	private static readonly string PathSave;

	private static readonly string PathSaveData;

	private static readonly string PathSaveRequests;

	private static readonly string InitCollectionsName;

	private static int _counter;

	private static readonly List<Type> ExceptRequestTypes;

	internal static void SaveCollections(IReadOnlyDictionary<string, Collection> collections)
	{
	}

	[AsyncStateMachine(typeof(_003CSaveRequestResult_003Ed__10))]
	internal static UniTask SaveRequestResult(IDataRequest request, IReadOnlyDictionary<string, Collection> collections)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CLoadCollections_003Ed__11))]
	public static UniTask<Dictionary<string, string>> LoadCollections(IReadOnlyDictionary<string, Collection> localCollections)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CLoadRequests_003Ed__12))]
	public static UniTask<List<(IDataRequest, Dictionary<string, string>)>> LoadRequests()
	{
		return default;
	}
}
