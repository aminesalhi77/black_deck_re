namespace UnityEngine.Localization.PropertyVariants.TrackedObjects;

[CustomTrackedObject(typeof(MeshFilter), False)]
[DisplayName("Mesh Filter", null)]
[Nullable(0)]
[NullableContext(1)]
public class TrackedMeshFilter : TrackedObject
{
	private const string k_MeshProperty = "m_Mesh"; //Field offset: 0x0
	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	private AsyncOperationHandle<Mesh> m_CurrentOperation; //Field offset: 0x28

	public TrackedMeshFilter() { }

	public virtual AsyncOperationHandle ApplyLocale(Locale variantLocale, Locale defaultLocale) { }

	public virtual bool CanTrackProperty(string propertyPath) { }

	private void MeshOperationCompleted(AsyncOperationHandle<Mesh> assetOp) { }

	private void SetMesh(Mesh mesh) { }

}

