namespace BlackDeck;

[Extension]
public static class CameraExtensions
{

	[Extension]
	[NullableContext(1)]
	public static Vector3 CanvasToWorldPoint(Camera camera, Vector3 position) { }

}

