namespace System.Text.Json;

internal abstract class JsonNamingPolicy
{
	private static readonly JsonNamingPolicy CamelCase;

	public abstract string ConvertName(string name);
}
