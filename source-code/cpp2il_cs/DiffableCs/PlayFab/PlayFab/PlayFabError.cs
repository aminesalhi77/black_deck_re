namespace PlayFab;

[Nullable(0)]
[NullableContext(1)]
public class PlayFabError
{
	[ThreadStatic]
	private static StringBuilder _tempSb; //Field offset: 0x80000000
	public string ApiEndpoint; //Field offset: 0x10
	public int HttpCode; //Field offset: 0x18
	public string HttpStatus; //Field offset: 0x20
	public PlayFabErrorCode Error; //Field offset: 0x28
	public string ErrorMessage; //Field offset: 0x30
	public Dictionary<String, List`1<String>> ErrorDetails; //Field offset: 0x38
	public object CustomData; //Field offset: 0x40
	public Nullable<UInt32> RetryAfterSeconds; //Field offset: 0x48

	public PlayFabError() { }

	public string GenerateErrorReport(string functionName = "") { }

	public virtual string ToString() { }

}

