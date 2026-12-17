namespace System.Configuration;

public sealed class ConfigXmlDocument : XmlDocument, IConfigErrorInfo
{

	public string Filename
	{
		 get { } //Length: 56
	}

	public int LineNumber
	{
		 get { } //Length: 56
	}

	public ConfigXmlDocument() { }

	public string get_Filename() { }

	public int get_LineNumber() { }

	public void LoadSingleElement(string filename, XmlTextReader sourceReader) { }

	private override string System.Configuration.Internal.IConfigErrorInfo.get_Filename() { }

	private override int System.Configuration.Internal.IConfigErrorInfo.get_LineNumber() { }

}

