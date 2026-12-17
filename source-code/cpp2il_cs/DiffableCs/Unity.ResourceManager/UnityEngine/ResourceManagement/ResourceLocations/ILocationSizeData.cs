namespace UnityEngine.ResourceManagement.ResourceLocations;

[NullableContext(1)]
public interface ILocationSizeData
{

	public long ComputeSize(IResourceLocation location, ResourceManager resourceManager) { }

}

