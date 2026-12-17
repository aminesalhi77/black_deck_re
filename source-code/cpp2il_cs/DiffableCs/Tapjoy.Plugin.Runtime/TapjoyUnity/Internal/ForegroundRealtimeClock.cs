namespace TapjoyUnity.Internal;

internal static class ForegroundRealtimeClock
{
	private static float realtimeSpentWhilePaused; //Field offset: 0x0
	private static float realtimePaused; //Field offset: 0x4

	internal static float Realtime
	{
		internal get { } //Length: 84
	}

	internal static float get_Realtime() { }

	internal static void OnApplicationPause(bool paused) { }

}

