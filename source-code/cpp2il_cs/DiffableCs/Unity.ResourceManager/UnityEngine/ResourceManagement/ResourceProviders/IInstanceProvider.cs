namespace UnityEngine.ResourceManagement.ResourceProviders;

[NullableContext(1)]
public interface IInstanceProvider
{

	public GameObject ProvideInstance(ResourceManager resourceManager, AsyncOperationHandle<GameObject> prefabHandle, InstantiationParameters instantiateParameters) { }

	public void ReleaseInstance(ResourceManager resourceManager, GameObject instance) { }

}

