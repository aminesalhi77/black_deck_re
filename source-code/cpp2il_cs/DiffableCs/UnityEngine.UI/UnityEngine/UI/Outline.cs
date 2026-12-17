namespace UnityEngine.UI;

[AddComponentMenu("UI/Effects/Outline", 81)]
public class Outline : Shadow
{

	protected Outline() { }

	[NullableContext(1)]
	public virtual void ModifyMesh(VertexHelper vh) { }

}

