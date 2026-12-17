namespace Cysharp.Threading.Tasks;

[Nullable(0)]
[NullableContext(1)]
public class UnityWebRequestException : Exception
{
	[CompilerGenerated]
	private readonly UnityWebRequest <UnityWebRequest>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly Result <Result>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly string <Error>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly string <Text>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly long <ResponseCode>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly Dictionary<String, String> <ResponseHeaders>k__BackingField; //Field offset: 0xB8
	private string msg; //Field offset: 0xC0

	public string Error
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public virtual string Message
	{
		 get { } //Length: 108
	}

	public string Text
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public UnityWebRequest UnityWebRequest
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public UnityWebRequestException(UnityWebRequest unityWebRequest) { }

	[CompilerGenerated]
	public string get_Error() { }

	public virtual string get_Message() { }

	[CompilerGenerated]
	public string get_Text() { }

	[CompilerGenerated]
	public UnityWebRequest get_UnityWebRequest() { }

}

