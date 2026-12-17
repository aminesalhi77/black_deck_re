using System;

namespace GooglePlayGames.BasicApi.Nearby;

public struct NearbyConnectionConfiguration(Action<InitializationStatus> callback, long localClientId)
{
	public const int MaxUnreliableMessagePayloadLength = 1168;

	public const int MaxReliableMessagePayloadLength = 4096;

	private readonly Action<InitializationStatus> mInitializationCallback = null;

	private readonly long mLocalClientId = 0L;

	public long LocalClientId => 0L;

	public Action<InitializationStatus> InitializationCallback => null;
}
