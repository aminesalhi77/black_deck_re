namespace UnityEngine.ResourceManagement.Util;

[NullableContext(1)]
public interface IInitializableObject
{

	public bool Initialize(string id, string data) { }

	public AsyncOperationHandle<Boolean> InitializeAsync(ResourceManager rm, string id, string data) { }

}

