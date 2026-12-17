using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Text;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Nakama;
using Newtonsoft.Json.Linq;

namespace BlackDeck.Network;

public static class NetworkNakamaUtils
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CRequestPlayFabLink_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<JObject> _003C_003Et__builder;

		public ISession session;

		public IClient client;

		public CancellationToken cancellationToken;

		private string _003Ckey_003E5__2;

		private TaskAwaiter<IApiStorageObjects> _003C_003Eu__1;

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
	private struct _003CWritePlayFabLink_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string id;

		public string token;

		public bool delete;

		public ISession session;

		public IClient client;

		public CancellationToken cancellationToken;

		private string _003Cjson_003E5__2;

		private string _003Ckey_003E5__3;

		private TaskAwaiter<IApiStorageObjectAcks> _003C_003Eu__1;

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

	private const string KEY_LINK_PF = "pf_link_{0}";

	internal static readonly Utf16PreparedFormat<string, string, string> FormatForHash;

	internal static readonly Utf16PreparedFormat<string, string> FormatSecure;

	[AsyncStateMachine(typeof(_003CWritePlayFabLink_003Ed__1))]
	internal static UniTask WritePlayFabLink(IClient client, ISession session, string id, string token, bool delete, CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CRequestPlayFabLink_003Ed__2))]
	internal static UniTask<JObject> RequestPlayFabLink(IClient client, ISession session, CancellationToken cancellationToken)
	{
		return default;
	}

	internal static Dictionary<string, string> CreateSessionVars(string token)
	{
		return null;
	}

	internal static void UpdateParameters(this NetworkParametersBase parametersBase, NetworkNakamaContext? context = null)
	{
	}
}
