namespace SRF;

[Extension]
public static class SRFStringExtensions
{

	[Extension]
	[NullableContext(1)]
	public static string Fmt(string formatString, Object[] args) { }

}

