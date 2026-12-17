namespace System.ComponentModel;

public class WarningException : SystemException
{
	[CompilerGenerated]
	private readonly string <HelpUrl>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly string <HelpTopic>k__BackingField; //Field offset: 0x98

	public string HelpTopic
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string HelpUrl
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public WarningException() { }

	public WarningException(string message) { }

	public WarningException(string message, string helpUrl) { }

	public WarningException(string message, Exception innerException) { }

	public WarningException(string message, string helpUrl, string helpTopic) { }

	protected WarningException(SerializationInfo info, StreamingContext context) { }

	[CompilerGenerated]
	public string get_HelpTopic() { }

	[CompilerGenerated]
	public string get_HelpUrl() { }

	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

}

