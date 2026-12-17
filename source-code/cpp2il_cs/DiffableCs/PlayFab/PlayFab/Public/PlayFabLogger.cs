namespace PlayFab.Public;

public class PlayFabLogger : PlayFabLoggerBase
{

	public PlayFabLogger() { }

	protected virtual void BeginUploadLog() { }

	protected virtual void EndUploadLog() { }

	[NullableContext(1)]
	protected virtual void UploadLog(string message) { }

}

