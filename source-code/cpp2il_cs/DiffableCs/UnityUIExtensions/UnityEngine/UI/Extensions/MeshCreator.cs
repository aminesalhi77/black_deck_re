namespace UnityEngine.UI.Extensions;

[ExecuteInEditMode]
public class MeshCreator : MonoBehaviour
{

	public MeshCreator() { }

	[NullableContext(1)]
	public void CreateMesh(List<Vector2> points) { }

}

