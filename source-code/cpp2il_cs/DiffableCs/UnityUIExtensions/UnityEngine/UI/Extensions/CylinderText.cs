namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Effects/Extensions/Cylinder Text")]
[RequireComponent(typeof(Text), typeof(RectTransform))]
public class CylinderText : BaseMeshEffect
{
	public float radius; //Field offset: 0x28

	public CylinderText() { }

	protected virtual void Awake() { }

	[NullableContext(1)]
	public virtual void ModifyMesh(VertexHelper vh) { }

	protected virtual void OnEnable() { }

}

