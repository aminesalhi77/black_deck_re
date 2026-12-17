namespace CodeStage.AntiCheat.Utils;

[Nullable(0)]
[NullableContext(1)]
internal class TimeUtils
{
	public const long TicksPerSecond = 10000000; //Field offset: 0x0
	private const string RoutinesClassPath = "net.codestage.actk.androidnative.ACTkAndroidRoutines"; //Field offset: 0x0
	private static AndroidJavaClass routinesClass; //Field offset: 0x0
	private static bool androidTimeReadAttemptWasMade; //Field offset: 0x8

	public TimeUtils() { }

	protected virtual void Finalize() { }

	public static long GetEnvironmentTicks() { }

	public static long GetRealtimeTicks() { }

	public static long GetReliableTicks() { }

	private static long TryReadTicksFromAndroidRoutine() { }

}

