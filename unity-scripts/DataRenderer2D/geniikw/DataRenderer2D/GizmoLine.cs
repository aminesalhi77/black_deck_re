using UnityEngine;

namespace geniikw.DataRenderer2D;

public class GizmoLine : MonoBehaviour
{
	public Spline line;

	public Color color;

	public bool isOnlyViewSelected;

	public bool debugColor;

	private void OnDrawGizmos()
	{
	}

	private void OnDrawGizmosSelected()
	{
	}

	public Vector3 GetPosition(float r)
	{
		return default;
	}

	public Vector3 GetDirection(float r)
	{
		return default;
	}

	private void DrawLine()
	{
	}
}
