namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public static class EmailSupport
{

	private static string EscapeURL(string url) { }

	private static string GetMailUrl(string mailKey = null, string mailValue = null) { }

	private static string GetSupportStringBody(string mailKey = null, string mailValue = null) { }

	public static void SendEmail(string mailKey = null, string mailValue = null) { }

}

