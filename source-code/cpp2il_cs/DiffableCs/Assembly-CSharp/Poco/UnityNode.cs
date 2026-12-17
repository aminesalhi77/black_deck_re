namespace Poco;

[Nullable(0)]
[NullableContext(1)]
public class UnityNode : AbstractNode
{
	public static Dictionary<String, String> TypeNames; //Field offset: 0x0
	public static string DefaultTypeName; //Field offset: 0x8
	private GameObject gameObject; //Field offset: 0x18
	private Renderer renderer; //Field offset: 0x20
	private RectTransform rectTransform; //Field offset: 0x28
	private Rect rect; //Field offset: 0x30
	private Vector2 objectPos; //Field offset: 0x40
	private List<String> components; //Field offset: 0x48
	private Camera camera; //Field offset: 0x50

	private static UnityNode() { }

	public UnityNode(GameObject obj) { }

	public virtual Dictionary<String, Object> enumerateAttrs() { }

	private List<String> GameObjectAllComponents() { }

	private Single[] GameObjectAnchorInScreen(Renderer renderer, Rect rect, Vector3 objectPos) { }

	private bool GameObjectClickable(List<String> components) { }

	private int GameObjectLayer() { }

	private string GameObjectLayerName() { }

	private Single[] GameObjectPosInScreen(Vector3 objectPos, Renderer renderer, RectTransform rectTransform, Rect rect) { }

	private Rect GameObjectRect(Renderer renderer, RectTransform rectTransform) { }

	private Single[] GameObjectSizeInScreen(Rect rect, RectTransform rectTransform) { }

	private string GameObjectTag() { }

	private string GameObjectText() { }

	private bool GameObjectVisible(Renderer renderer, List<String> components) { }

	private Dictionary<String, Single> GameObjectzOrders() { }

	public virtual object getAttr(string attrName) { }

	public virtual List<AbstractNode> getChildren() { }

	private string GetImageSourceTexture() { }

	public virtual AbstractNode getParent() { }

	private Dictionary<String, Object> GetPayload() { }

	private Canvas GetRootCanvas(GameObject gameObject) { }

	private string GuessObjectTypeFromComponentNames(List<String> components) { }

	protected static Rect RectTransformToScreenSpace(RectTransform rectTransform) { }

	protected static Rect RendererToScreenSpace(Camera camera, Renderer renderer) { }

	public static bool SetText(GameObject go, string textVal) { }

	protected static Vector2 WorldToGUIPoint(Camera camera, Vector3 world) { }

}

