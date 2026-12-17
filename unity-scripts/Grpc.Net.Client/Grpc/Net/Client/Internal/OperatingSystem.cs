using System;

namespace Grpc.Net.Client.Internal;

internal sealed class OperatingSystem : IOperatingSystem
{
	public static readonly OperatingSystem Instance;

	private readonly Lazy<bool> _isWindowsServer;

	public bool IsBrowser { get; }

	public bool IsAndroid { get; }

	public bool IsWindows { get; }

	public bool IsWindowsServer => false;

	public Version OSVersion { get; }

	private OperatingSystem()
	{
	}
}
