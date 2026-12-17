namespace System.Net.Http;

public class FormUrlEncodedContent : ByteArrayContent
{

	public FormUrlEncodedContent(IEnumerable<KeyValuePair`2<String, String>> nameValueCollection) { }

	private static Byte[] EncodeContent(IEnumerable<KeyValuePair`2<String, String>> nameValueCollection) { }

	private static Byte[] SerializeValue(string value) { }

}

