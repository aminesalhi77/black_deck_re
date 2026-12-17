namespace UnityEngine.Rendering;

[NullableContext(1)]
public interface IVolumeDebugSettings2 : IVolumeDebugSettings
{

	public Type targetRenderPipeline
	{
		 get { } //Length: 0
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1})]
	public List<ValueTuple`2<String, Type>> volumeComponentsPathAndType
	{
		 get { } //Length: 0
	}

	public Type get_targetRenderPipeline() { }

	public List<ValueTuple`2<String, Type>> get_volumeComponentsPathAndType() { }

}

