namespace geniikw.DataRenderer2D;

public class GizmoLine : MonoBehaviour
{
	public Spline line; //Field offset: 0x20
	public Color color; //Field offset: 0xC8
	public bool isOnlyViewSelected; //Field offset: 0xD8
	public bool debugColor; //Field offset: 0xD9

	public GizmoLine() { }

	private void DrawLine() { }

	public Vector3 GetDirection(float r) { }

	public Vector3 GetPosition(float r) { }

	private void OnDrawGizmos() { }

	private void OnDrawGizmosSelected() { }

}

