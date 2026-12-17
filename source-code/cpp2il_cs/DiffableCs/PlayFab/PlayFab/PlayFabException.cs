namespace PlayFab;

public class PlayFabException : Exception
{
	public readonly PlayFabExceptionCode Code; //Field offset: 0x8C

	[NullableContext(1)]
	public PlayFabException(PlayFabExceptionCode code, string message) { }

}

