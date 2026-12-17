namespace UnityEngine.Localization.Components;

[AddComponentMenu("Localization/Asset/Localize Prefab Event")]
[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
[NullableContext(1)]
public class LocalizedGameObjectEvent : LocalizedAssetEvent<GameObject, LocalizedGameObject, UnityEventGameObject>
{
	private GameObject m_Current; //Field offset: 0x38

	public LocalizedGameObjectEvent() { }

	protected virtual void UpdateAsset(GameObject localizedAsset) { }

}

