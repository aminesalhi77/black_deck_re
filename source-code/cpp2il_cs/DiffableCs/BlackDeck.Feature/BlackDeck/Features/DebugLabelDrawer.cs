namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class DebugLabelDrawer : MonoBehaviour
{
	[NullableContext(0)]
	private abstract class Drawer
	{

		protected Drawer() { }

		[NullableContext(1)]
		public abstract void Draw(Action<IPoolElement, String> drawAction) { }

	}

	[Nullable(0)]
	private class Drawer : Drawer
	{
		private IAssets _assets; //Field offset: 0x0
		private Func<T, String> _labelFunction; //Field offset: 0x0

		public Drawer`1(IAssets assets, Func<T, String> labelFunction) { }

		public virtual void Draw(Action<IPoolElement, String> drawAction) { }

	}

	private Texture2D _backgroundTexture; //Field offset: 0x20
	private Texture2D _transparentTexture; //Field offset: 0x28
	private readonly Dictionary<Type, Drawer> _drawers; //Field offset: 0x30

	public DebugLabelDrawer() { }

	public void AddTypeForDrawer(Func<T, String> labelFunction) { }

	private void Awake() { }

	private void DrawLabel(IPoolElement poolElement, string label) { }

	private void OnGUI() { }

	[NullableContext(0)]
	public void RemoveTypeForDrawer() { }

}

