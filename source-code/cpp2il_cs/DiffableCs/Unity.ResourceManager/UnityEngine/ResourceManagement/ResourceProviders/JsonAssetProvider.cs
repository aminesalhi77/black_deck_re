namespace UnityEngine.ResourceManagement.ResourceProviders;

[DisplayName("JSON Asset Provider")]
public class JsonAssetProvider : TextDataProvider
{

	public JsonAssetProvider() { }

	[NullableContext(1)]
	public virtual object Convert(Type type, string text) { }

}

