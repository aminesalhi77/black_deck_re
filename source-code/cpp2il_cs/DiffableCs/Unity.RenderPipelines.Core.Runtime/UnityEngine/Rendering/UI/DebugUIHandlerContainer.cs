namespace UnityEngine.Rendering.UI;

[Nullable(0)]
[NullableContext(1)]
public class DebugUIHandlerContainer : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		[Nullable(0)]
		public DebugUIHandlerWidget widget; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

		[NullableContext(0)]
		internal bool <IsDirectChild>b__0(DebugUIHandlerWidget x) { }

	}

	[SerializeField]
	public RectTransform contentHolder; //Field offset: 0x20

	public DebugUIHandlerContainer() { }

	private List<DebugUIHandlerWidget> GetActiveChildren() { }

	internal DebugUIHandlerWidget GetFirstItem() { }

	internal DebugUIHandlerWidget GetLastItem() { }

	internal bool IsDirectChild(DebugUIHandlerWidget widget) { }

}

