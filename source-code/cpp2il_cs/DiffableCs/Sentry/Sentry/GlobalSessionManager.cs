namespace Sentry;

[Nullable(0)]
[NullableContext(2)]
internal class GlobalSessionManager : ISessionManager
{
	[CompilerGenerated]
	private static class <>O
	{
		[Nullable(0)]
		public static Func<JsonElement, PersistedSessionUpdate> <0>__FromJson; //Field offset: 0x0

	}

	[Nullable(1)]
	private readonly ISystemClock _clock; //Field offset: 0x10
	[Nullable(1)]
	private readonly Func<String, PersistedSessionUpdate> _persistedSessionProvider; //Field offset: 0x18
	[Nullable(1)]
	private readonly SentryOptions _options; //Field offset: 0x20
	private readonly string _persistenceDirectoryPath; //Field offset: 0x28
	private SentrySession _currentSession; //Field offset: 0x30
	private Nullable<DateTimeOffset> _lastPauseTimestamp; //Field offset: 0x38

	[NullableContext(1)]
	public GlobalSessionManager(SentryOptions options, ISystemClock clock = null, Func<String, PersistedSessionUpdate> persistedSessionProvider = null) { }

	[CompilerGenerated]
	[NullableContext(1)]
	private PersistedSessionUpdate <.ctor>b__11_0(string filePath) { }

	private void DeletePersistedSession() { }

	[NullableContext(1)]
	private SessionUpdate EndSession(SentrySession session, DateTimeOffset timestamp, SessionEndStatus status) { }

	public override SessionUpdate EndSession(DateTimeOffset timestamp, SessionEndStatus status) { }

	public override SessionUpdate EndSession(SessionEndStatus status) { }

	public override void PauseSession() { }

	[NullableContext(1)]
	private void PersistSession(SessionUpdate update, Nullable<DateTimeOffset> pauseTimestamp = null) { }

	public override SessionUpdate ReportError() { }

	[NullableContext(1)]
	public override IReadOnlyList<SessionUpdate> ResumeSession() { }

	public override SessionUpdate StartSession() { }

	public override SessionUpdate TryRecoverPersistedSession() { }

}

