namespace BlackDeck;

public interface IConfigRemoteAssets : IEnumerable<ValueTuple`2<String, String>>, IEnumerable
{

	[NullableContext(1)]
	public bool TryGetSpriteMock(string key, out string value) { }

}

