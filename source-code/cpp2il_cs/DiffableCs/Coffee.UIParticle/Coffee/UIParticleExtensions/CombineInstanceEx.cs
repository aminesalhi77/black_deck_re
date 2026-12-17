namespace Coffee.UIParticleExtensions;

[Nullable(0)]
[NullableContext(1)]
internal class CombineInstanceEx
{
	private int count; //Field offset: 0x10
	public long hash; //Field offset: 0x18
	public int index; //Field offset: 0x20
	private readonly List<CombineInstance> combineInstances; //Field offset: 0x28
	public Mesh mesh; //Field offset: 0x30
	public Matrix4x4 transform; //Field offset: 0x38

	public CombineInstanceEx() { }

	public void Clear() { }

	public void Combine() { }

	public void Push(Mesh mesh, Matrix4x4 transform) { }

}

