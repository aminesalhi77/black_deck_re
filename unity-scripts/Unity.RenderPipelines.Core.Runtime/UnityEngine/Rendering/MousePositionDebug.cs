namespace UnityEngine.Rendering;

public class MousePositionDebug
{
	private static MousePositionDebug s_Instance;

	public static MousePositionDebug instance => null;

	public void Build()
	{
	}

	public void Cleanup()
	{
	}

	public Vector2 GetMousePosition(float ScreenHeight, bool sceneView)
	{
		return default;
	}

	private Vector2 GetInputMousePosition()
	{
		return default;
	}

	public Vector2 GetMouseClickPosition(float ScreenHeight)
	{
		return default;
	}
}
