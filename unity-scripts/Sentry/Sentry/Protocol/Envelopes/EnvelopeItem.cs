using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Sentry.Extensibility;
using Sentry.Internal;

namespace Sentry.Protocol.Envelopes;

public sealed class EnvelopeItem : ISerializable, IDisposable
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CBufferPayloadAsync_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<MemoryStream> _003C_003Et__builder;

		public EnvelopeItem _003C_003E4__this;

		public IDiagnosticLogger logger;

		public CancellationToken cancellationToken;

		private MemoryStream _003Cbuffer_003E5__2;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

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
	private struct _003CDeserializeAsync_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<EnvelopeItem> _003C_003Et__builder;

		public Stream stream;

		public CancellationToken cancellationToken;

		private Dictionary<string, object?> _003Cheader_003E5__2;

		private ISerializable _003Cpayload_003E5__3;

		private ConfiguredTaskAwaitable<Dictionary<string, object?>>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable<ISerializable>.ConfiguredTaskAwaiter _003C_003Eu__2;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__3;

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
	private struct _003CDeserializeHeaderAsync_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<Dictionary<string, object?>> _003C_003Et__builder;

		public Stream stream;

		public CancellationToken cancellationToken;

		private ConfiguredTaskAwaitable<byte[]>.ConfiguredTaskAwaiter _003C_003Eu__1;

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
	private struct _003CDeserializePayloadAsync_003Ed__46 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<ISerializable> _003C_003Et__builder;

		public IReadOnlyDictionary<string, object?> header;

		public Stream stream;

		public CancellationToken cancellationToken;

		private ConfiguredTaskAwaitable<byte[]>.ConfiguredTaskAwaiter _003C_003Eu__1;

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
	private struct _003CSerializeAsync_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public EnvelopeItem _003C_003E4__this;

		public IDiagnosticLogger logger;

		public CancellationToken cancellationToken;

		public Stream stream;

		private MemoryStream _003CpayloadBuffer_003E5__2;

		private ConfiguredTaskAwaitable<MemoryStream>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private MemoryStream _003C_003E7__wrap2;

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
	private struct _003CSerializeHeaderAsync_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public Stream stream;

		public IReadOnlyDictionary<string, object?> header;

		public IDiagnosticLogger logger;

		public CancellationToken cancellationToken;

		private ConfiguredAsyncDisposable _003C_003E7__wrap1;

		private object _003C_003E7__wrap2;

		private int _003C_003E7__wrap3;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter _003C_003Eu__2;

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

	public IReadOnlyDictionary<string, object?> Header { get; }

	public ISerializable Payload { get; }

	internal DataCategory DataCategory => default;

	public EnvelopeItem(IReadOnlyDictionary<string, object?> header, ISerializable payload)
	{
	}

	public string? TryGetType()
	{
		return null;
	}

	public long? TryGetLength()
	{
		return null;
	}

	internal long? TryGetOrRecalculateLength()
	{
		return null;
	}

	public string? TryGetFileName()
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CBufferPayloadAsync_003Ed__27))]
	private Task<MemoryStream> BufferPayloadAsync(IDiagnosticLogger? logger, CancellationToken cancellationToken)
	{
		return null;
	}

	private MemoryStream BufferPayload(IDiagnosticLogger? logger)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CSerializeHeaderAsync_003Ed__29))]
	private static Task SerializeHeaderAsync(Stream stream, IReadOnlyDictionary<string, object?> header, IDiagnosticLogger? logger, CancellationToken cancellationToken)
	{
		return null;
	}

	private static void SerializeHeader(Stream stream, IReadOnlyDictionary<string, object?> header, IDiagnosticLogger? logger)
	{
	}

	[AsyncStateMachine(typeof(_003CSerializeAsync_003Ed__31))]
	public Task SerializeAsync(Stream stream, IDiagnosticLogger? logger, CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	public void Serialize(Stream stream, IDiagnosticLogger? logger)
	{
	}

	public void Dispose()
	{
	}

	public static EnvelopeItem FromEvent(SentryEvent @event)
	{
		return null;
	}

	public static EnvelopeItem FromTransaction(SentryTransaction transaction)
	{
		return null;
	}

	internal static EnvelopeItem FromProfileInfo(ISerializable source)
	{
		return null;
	}

	public static EnvelopeItem FromSession(SessionUpdate sessionUpdate)
	{
		return null;
	}

	internal static EnvelopeItem FromAttachment(SentryAttachment attachment, Stream stream)
	{
		return null;
	}

	internal static EnvelopeItem FromClientReport(ClientReport report)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CDeserializeHeaderAsync_003Ed__45))]
	private static Task<Dictionary<string, object>> DeserializeHeaderAsync(Stream stream, CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CDeserializePayloadAsync_003Ed__46))]
	private static Task<ISerializable> DeserializePayloadAsync(Stream stream, IReadOnlyDictionary<string, object?> header, CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CDeserializeAsync_003Ed__47))]
	public static Task<EnvelopeItem> DeserializeAsync(Stream stream, CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}
}
