using System;
using System.Buffers;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Grpc.Core;
using Grpc.Net.Compression;
using Microsoft.Extensions.Logging;

namespace Grpc.Net.Client.Internal;

internal static class StreamExtensions
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CReadMessageAsync_003Ed__4<TResponse> : IAsyncStateMachine where TResponse : class
	{
		public int _003C_003E1__state;

		public AsyncValueTaskMethodBuilder<TResponse> _003C_003Et__builder;

		public GrpcCall call;

		public CancellationToken cancellationToken;

		public Stream responseStream;

		public string grpcEncoding;

		public Func<DeserializationContext, TResponse> deserializer;

		public bool singleMessage;

		private byte[] _003Cbuffer_003E5__2;

		private int _003Creceived_003E5__3;

		private bool _003Ccompressed_003E5__4;

		private int _003Clength_003E5__5;

		private TResponse _003Cmessage_003E5__6;

		private ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__2;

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
	private struct _003CReadMessageContentAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public int length;

		public Stream responseStream;

		public Memory<byte> messageData;

		public CancellationToken cancellationToken;

		private int _003Creceived_003E5__2;

		private ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter _003C_003Eu__1;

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
	private struct _003CWriteMessageAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public GrpcCall call;

		public Stream stream;

		public ReadOnlyMemory<byte> data;

		public CancellationToken cancellationToken;

		private ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter _003C_003Eu__1;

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
	private struct _003CWriteMessageAsync_003Ed__9<TMessage> : IAsyncStateMachine where TMessage : notnull
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public GrpcCall call;

		public CallOptions callOptions;

		public Action<TMessage, SerializationContext> serializer;

		public TMessage message;

		public Stream stream;

		private GrpcCallSerializationContext _003CserializationContext_003E5__2;

		private ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter _003C_003Eu__1;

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

	private static readonly Status ReceivedMessageExceedsLimitStatus;

	private static readonly Status NoMessageEncodingMessageStatus;

	private static readonly Status IdentityMessageEncodingMessageStatus;

	private static Status CreateUnknownMessageEncodingMessageStatus(string unsupportedEncoding, IEnumerable<string> supportedEncodings)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CReadMessageAsync_003Ed__4<>))]
	public static ValueTask<TResponse> ReadMessageAsync<TResponse>(this Stream responseStream, GrpcCall call, Func<DeserializationContext, TResponse> deserializer, string grpcEncoding, bool singleMessage, CancellationToken cancellationToken) where TResponse : class
	{
		return default;
	}

	private static int ReadMessageLength(Span<byte> header)
	{
		return 0;
	}

	[AsyncStateMachine(typeof(_003CReadMessageContentAsync_003Ed__6))]
	private static Task ReadMessageContentAsync(Stream responseStream, Memory<byte> messageData, int length, CancellationToken cancellationToken)
	{
		return null;
	}

	private static bool TryDecompressMessage(ILogger logger, string compressionEncoding, Dictionary<string, ICompressionProvider> compressionProviders, byte[] messageData, int length, out ReadOnlySequence<byte> result)
	{
		result = default;
		return false;
	}

	private static bool ReadCompressedFlag(byte flag)
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CWriteMessageAsync_003Ed__9<>))]
	public static Task WriteMessageAsync<TMessage>(this Stream stream, GrpcCall call, TMessage message, Action<TMessage, SerializationContext> serializer, CallOptions callOptions) where TMessage : notnull
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CWriteMessageAsync_003Ed__10))]
	public static Task WriteMessageAsync(this Stream stream, GrpcCall call, ReadOnlyMemory<byte> data, CancellationToken cancellationToken)
	{
		return null;
	}

	private static bool IsCancellationException(Exception ex)
	{
		return false;
	}

	private static bool TryCreateCallCompleteException(Exception originalException, GrpcCall call, [NotNullWhen(true)] out Exception? exception)
	{
		exception = null;
		return false;
	}
}
