namespace UnityEngine.UI;

[AddComponentMenu("UI/Effects/Position As UV1", 82)]
public class PositionAsUV1 : BaseMeshEffect
{

	protected PositionAsUV1() { }

	[NullableContext(1)]
	public virtual void ModifyMesh(VertexHelper vh) { }

}

