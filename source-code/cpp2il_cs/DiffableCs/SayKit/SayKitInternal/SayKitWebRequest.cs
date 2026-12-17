namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
public class SayKitWebRequest
{
	private const string DefaultText = ""; //Field offset: 0x0
	[CompilerGenerated]
	private readonly string <Url>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <Text>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <ErrorMessage>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <IsDone>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private Dictionary<String, String> <ResponseHeaders>k__BackingField; //Field offset: 0x30

	public private string ErrorMessage
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private bool IsDone
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public private Dictionary<String, String> ResponseHeaders
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private string Text
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private string Url
	{
		[CompilerGenerated]
		private get { } //Length: 8
	}

	public SayKitWebRequest(string url) { }

	[CompilerGenerated]
	public string get_ErrorMessage() { }

	[CompilerGenerated]
	public bool get_IsDone() { }

	[CompilerGenerated]
	public Dictionary<String, String> get_ResponseHeaders() { }

	[CompilerGenerated]
	public string get_Text() { }

	[CompilerGenerated]
	private string get_Url() { }

	public bool SendAndWait(float timeout = -1) { }

	[CompilerGenerated]
	private void set_ErrorMessage(string value) { }

	[CompilerGenerated]
	private void set_IsDone(bool value) { }

	[CompilerGenerated]
	private void set_ResponseHeaders(Dictionary<String, String> value) { }

	[CompilerGenerated]
	private void set_Text(string value) { }

}

