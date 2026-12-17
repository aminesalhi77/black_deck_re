namespace Sentry;

[NullableContext(1)]
public interface IHasTags
{

	public IReadOnlyDictionary<String, String> Tags
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<String, String> get_Tags() { }

	public void SetTag(string key, string value) { }

}

