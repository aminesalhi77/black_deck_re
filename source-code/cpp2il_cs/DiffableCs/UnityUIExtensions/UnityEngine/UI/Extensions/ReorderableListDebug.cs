namespace UnityEngine.UI.Extensions;

public class ReorderableListDebug : MonoBehaviour
{
	[Nullable(1)]
	public Text DebugLabel; //Field offset: 0x20

	public ReorderableListDebug() { }

	private void Awake() { }

	private void ElementDropped(ReorderableListEventStruct droppedStruct) { }

}

