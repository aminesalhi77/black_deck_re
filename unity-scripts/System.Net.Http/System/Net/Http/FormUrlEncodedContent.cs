using System.Collections.Generic;

namespace System.Net.Http;

public class FormUrlEncodedContent : ByteArrayContent
{
	public FormUrlEncodedContent(IEnumerable<KeyValuePair<string, string>> nameValueCollection)
		: base(null)
	{
	}

	private static byte[] EncodeContent(IEnumerable<KeyValuePair<string, string>> nameValueCollection)
	{
		return null;
	}

	private static byte[] SerializeValue(string value)
	{
		return null;
	}
}
