namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/DragCorrector")]
[RequireComponent(typeof(EventSystem))]
public class DragCorrector : MonoBehaviour
{
	public int baseTH; //Field offset: 0x20
	public int basePPI; //Field offset: 0x24
	public int dragTH; //Field offset: 0x28

	public DragCorrector() { }

	private void Start() { }

}

