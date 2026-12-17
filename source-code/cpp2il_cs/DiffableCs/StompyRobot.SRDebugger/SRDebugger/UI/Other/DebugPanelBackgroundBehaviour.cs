namespace SRDebugger.UI.Other;

[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(StyleComponent))]
public class DebugPanelBackgroundBehaviour : SRMonoBehaviour
{
	private StyleComponent _styleComponent; //Field offset: 0x30
	public string TransparentStyleKey; //Field offset: 0x38
	[SerializeField]
	private StyleSheet _styleSheet; //Field offset: 0x40

	public DebugPanelBackgroundBehaviour() { }

	private void Awake() { }

}

