namespace UnityEngine.ResourceManagement.ResourceProviders;

public class InstanceProvider : IInstanceProvider
{
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 0, 1})]
	private Dictionary<GameObject, AsyncOperationHandle`1<GameObject>> m_InstanceObjectToPrefabHandle; //Field offset: 0x10

	public InstanceProvider() { }

	[NullableContext(1)]
	public override GameObject ProvideInstance(ResourceManager resourceManager, AsyncOperationHandle<GameObject> prefabHandle, InstantiationParameters instantiateParameters) { }

	[NullableContext(1)]
	public override void ReleaseInstance(ResourceManager resourceManager, GameObject instance) { }

}

