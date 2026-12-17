using System.Collections.Generic;

namespace Facebook.Unity;

public class FBLocation
{
	public string ID { get; private set; }

	public string Name { get; private set; }

	internal FBLocation(string id, string name)
	{
	}

	internal static FBLocation FromDictionary(string prefix, IDictionary<string, string> dictionary)
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}
}
