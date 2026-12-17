using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using Grpc.Core;
using Grpc.Net.Compression;

namespace Grpc.Net.Client.Internal;

internal static class GrpcProtocolConstants
{
	[CompilerGenerated]
	private sealed class _003CGetDebugEnumerator_003Ed__26 : IEnumerator<KeyValuePair<string, object>>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private KeyValuePair<string, object> _003C_003E2__current;

		public ChannelBase channel;

		public IMethod method;

		public object request;

		KeyValuePair<string, object> IEnumerator<KeyValuePair<string, object>>.Current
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
		public _003CGetDebugEnumerator_003Ed__26(int _003C_003E1__state)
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

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	public static readonly Version Http2Version;

	internal static readonly MediaTypeHeaderValue GrpcContentTypeHeaderValue;

	internal static readonly Dictionary<string, ICompressionProvider> DefaultCompressionProviders;

	internal static readonly string DefaultMessageAcceptEncodingValue;

	internal static readonly string UserAgentHeader;

	internal static readonly string UserAgentHeaderValue;

	internal static readonly string TEHeader;

	internal static readonly string TEHeaderValue;

	internal static readonly Status DeadlineExceededStatus;

	internal static readonly Status ThrottledStatus;

	internal static Status CreateClientCanceledStatus(Exception? exception)
	{
		return default;
	}

	internal static Status CreateDisposeCanceledStatus(Exception? exception)
	{
		return default;
	}

	internal static string GetMessageAcceptEncoding(Dictionary<string, ICompressionProvider> compressionProviders)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CGetDebugEnumerator_003Ed__26))]
	public static IEnumerator<KeyValuePair<string, object>> GetDebugEnumerator(ChannelBase channel, IMethod method, object? request)
	{
		return null;
	}

	static GrpcProtocolConstants()
	{
	}
}
