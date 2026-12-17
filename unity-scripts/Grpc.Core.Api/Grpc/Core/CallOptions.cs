using System;
using System.Threading;
using Grpc.Core.Internal;

namespace Grpc.Core;

public struct CallOptions(Metadata? headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken), WriteOptions? writeOptions = null, ContextPropagationToken? propagationToken = null, CallCredentials? credentials = null)
{
	private Metadata? headers = null;

	private DateTime? deadline = null;

	private CancellationToken cancellationToken = default;

	private WriteOptions? writeOptions = null;

	private ContextPropagationToken? propagationToken = null;

	private CallCredentials? credentials = null;

	private CallFlags flags = (CallFlags)0;

	public Metadata? Headers => null;

	public DateTime? Deadline => null;

	public CancellationToken CancellationToken => default;

	public WriteOptions? WriteOptions => null;

	public CallCredentials? Credentials => null;
}
