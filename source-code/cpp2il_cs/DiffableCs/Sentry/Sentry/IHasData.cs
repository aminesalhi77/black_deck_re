namespace Sentry;

[NullableContext(1)]
public interface IHasData
{

	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	public IReadOnlyDictionary<String, Object> Data
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<String, Object> get_Data() { }

}

