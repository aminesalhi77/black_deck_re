namespace BlackDeck;

public static class DebugX
{

	public static void ClearConsoleLog() { }

	public static void DrawCross(Vector2 pos, Color color, float duration = 0, float size = 0.2) { }

	private static void DrawEllipse(Vector3 pos, float radiusX, float radiusY, int segments, Color color, float duration = 0) { }

	public static void DrawGizmosRect(Rect rect) { }

	public static void DrawGrid(Rect rect, Color color, float step = 1, float duration = 0) { }

	public static void DrawLine(Vector2 p1, Vector2 p2, Color color, float duration = 0) { }

	public static void DrawRect(Rect rect, Color color, float duration = 0) { }

	public static void DrawRect(Vector2 min, Vector2 max, Color color, float duration = 0) { }

	[NullableContext(1)]
	public static void DrawString(string text, Vector3 worldPos, Nullable<Color> textColor = null, float duration = 0) { }

	public static void DrawTriangle(Vector2 p1, Vector2 p2, Vector2 p3, Color color, float duration = 0) { }

}

