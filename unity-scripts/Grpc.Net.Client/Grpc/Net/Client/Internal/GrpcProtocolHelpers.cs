using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Grpc.Core;
using Grpc.Net.Compression;

namespace Grpc.Net.Client.Internal;

internal static class GrpcProtocolHelpers
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CReadCredentialMetadata_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public CallCredentials credentials;

		public DefaultCallCredentialsConfigurator configurator;

		public GrpcChannel channel;

		public IMethod method;

		public CancellationToken cancellationToken;

		public HttpRequestMessage message;

		private Metadata _003Cmetadata_003E5__2;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

		private IEnumerator<CallCredentials> _003C_003E7__wrap2;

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

	public static byte[] ParseBinaryHeader(string base64)
	{
		return null;
	}

	public static Metadata BuildMetadata(HttpHeaders responseHeaders)
	{
		return null;
	}

	internal static bool ShouldSkipHeader(string name)
	{
		return false;
	}

	private static long TimeoutRoundUpToThreeSignificantFigures(long x)
	{
		return 0L;
	}

	private static string FormatTimeout(long value, char ext)
	{
		return null;
	}

	private static string EncodeTimeoutSeconds(long sec)
	{
		return null;
	}

	private static string EncodeTimeoutMilliseconds(long x)
	{
		return null;
	}

	public static string EncodeTimeout(long timeout)
	{
		return null;
	}

	internal static string GetRequestEncoding(HttpRequestHeaders headers)
	{
		return null;
	}

	internal static string GetGrpcEncoding(HttpResponseMessage response)
	{
		return null;
	}

	internal static string GetMessageAcceptEncoding(Dictionary<string, ICompressionProvider> compressionProviders)
	{
		return null;
	}

	internal static bool CanWriteCompressed(WriteOptions? writeOptions)
	{
		return false;
	}

	internal static AuthInterceptorContext CreateAuthInterceptorContext(Uri baseAddress, IMethod method, CancellationToken cancellationToken)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CReadCredentialMetadata_003Ed__14))]
	internal static Task ReadCredentialMetadata(DefaultCallCredentialsConfigurator configurator, GrpcChannel channel, HttpRequestMessage message, IMethod method, CallCredentials credentials, CancellationToken cancellationToken)
	{
		return null;
	}

	public static void AddHeader(HttpRequestHeaders headers, Metadata.Entry entry)
	{
	}

	public static string? GetHeaderValue(HttpHeaders? headers, string name, bool first = false)
	{
		return null;
	}

	public static Status GetResponseStatus(HttpResponseMessage httpResponse, bool isBrowser, bool isWinHttp)
	{
		return default;
	}

	public static bool TryGetStatusCore(HttpHeaders headers, [NotNullWhen(true)] out Status? status)
	{
		status = null;
		return false;
	}

	public static StatusCode ResolveRpcExceptionStatusCode(Exception ex)
	{
		return StatusCode.OK;
	}

	public static Status CreateStatusFromException(string summary, Exception ex, StatusCode? statusCode = null)
	{
		return default;
	}
}
