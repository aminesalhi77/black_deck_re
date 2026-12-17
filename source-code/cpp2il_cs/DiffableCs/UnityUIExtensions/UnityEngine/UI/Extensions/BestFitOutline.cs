namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Effects/Extensions/BestFit Outline")]
public class BestFitOutline : Shadow
{

	protected BestFitOutline() { }

	[NullableContext(1)]
	public virtual void ModifyMesh(Mesh mesh) { }

}

