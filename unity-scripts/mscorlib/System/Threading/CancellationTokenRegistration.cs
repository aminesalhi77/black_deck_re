using System.Threading.Tasks;

namespace System.Threading;

public readonly struct CancellationTokenRegistration : IEquatable<CancellationTokenRegistration>, IDisposable, IAsyncDisposable
{
	private readonly CancellationCallbackInfo m_callbackInfo = null;

	private readonly SparselyPopulatedArrayAddInfo<CancellationCallbackInfo> m_registrationInfo = default;

	internal CancellationTokenRegistration(CancellationCallbackInfo callbackInfo, SparselyPopulatedArrayAddInfo<CancellationCallbackInfo> registrationInfo)
	{
	}

	public bool Unregister()
	{
		return false;
	}

	public void Dispose()
	{
	}

	public static bool operator ==(CancellationTokenRegistration left, CancellationTokenRegistration right)
	{
		return false;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public bool Equals(CancellationTokenRegistration other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public ValueTask DisposeAsync()
	{
		return default;
	}
}
