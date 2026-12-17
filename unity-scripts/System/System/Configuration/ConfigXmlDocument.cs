using System.Configuration.Internal;
using System.Xml;

namespace System.Configuration;

public sealed class ConfigXmlDocument : XmlDocument, IConfigErrorInfo
{
	public string Filename => null;

	public int LineNumber => 0;

	string IConfigErrorInfo.Filename => null;

	int IConfigErrorInfo.LineNumber => 0;

	public void LoadSingleElement(string filename, XmlTextReader sourceReader)
	{
	}
}
