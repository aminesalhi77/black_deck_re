using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using JetBrains.Annotations;
using Nakama;
using UnityEngine.Networking;

namespace BlackDeck.Network;

public sealed class NetworkNakamaAdapterUnityWebRequestAdvance : IHttpAdapter
{
	private sealed class LoggerUnity : Nakama.ILogger
	{
		public void DebugFormat(string format, params object[] args)
		{
		}

		public void ErrorFormat(string format, params object[] args)
		{
		}

		public void InfoFormat(string format, params object[] args)
		{
		}

		public void WarnFormat(string format, params object[] args)
		{
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSend_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<string> _003C_003Et__builder;

		public NetworkNakamaAdapterUnityWebRequestAdvance _003C_003E4__this;

		public IDictionary<string, string> headers;

		public string method;

		public Uri uri;

		public byte[] body;

		public CancellationToken? cancellationToken;

		private UnityWebRequest _003Cwww_003E5__2;

		private CancellationToken _003Ctoken_003E5__3;

		private DateTime _003CstartTime_003E5__4;

		private UniTask.Awaiter _003C_003Eu__1;

		private UniTask<UnityWebRequest>.Awaiter _003C_003Eu__2;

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

	private readonly INetworkTimeTracker _timeTracker;

	private readonly LoadBalancerSession? _loadBalancerSession;

	private readonly LoggerUnity _logger;

	public TransientExceptionDelegate TransientExceptionDelegate => null;

	public Nakama.ILogger Logger
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public NetworkNakamaAdapterUnityWebRequestAdvance(INetworkTimeTracker timeTracker, LoadBalancerSession? loadBalancerSession)
	{
	}

	[NotNull]
	[Pure]
	private static ApiResponseException GenerateTimeout()
	{
		return null;
	}

	[Pure]
	[NotNull]
	private static ApiResponseException GenerateReport([NotNull] UnityWebRequestException exception)
	{
		return null;
	}

	[Pure]
	[NotNull]
	private static ApiResponseException GenerateReport([NotNull] UnityWebRequest request, Exception requestException = null)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CSend_003Ed__7))]
	private UniTask<string> Send(string method, Uri uri, IDictionary<string, string> headers, byte[] body, CancellationToken? cancellationToken)
	{
		return default;
	}

	public Task<string> SendAsync(string method, Uri uri, IDictionary<string, string> headers, byte[] body, int timeout = 3, CancellationToken? cancellationToken = null)
	{
		return null;
	}

	private static string GetStepName(Uri uri)
	{
		return null;
	}

	private void TrackTime(Uri uri, DateTime startTime, HttpStatusCode code)
	{
	}

	private static UnityWebRequest BuildRequest(string method, Uri uri, IDictionary<string, string> headers, byte[] body)
	{
		return null;
	}

	private static bool IsTransientException(Exception e)
	{
		return false;
	}
}
