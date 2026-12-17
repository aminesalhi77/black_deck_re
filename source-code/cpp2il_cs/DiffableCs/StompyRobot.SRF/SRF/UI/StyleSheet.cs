namespace SRF.UI;

[Nullable(0)]
[NullableContext(1)]
public class StyleSheet : ScriptableObject
{
	[SerializeField]
	private List<String> _keys; //Field offset: 0x18
	[SerializeField]
	private List<Style> _styles; //Field offset: 0x20
	[SerializeField]
	public StyleSheet Parent; //Field offset: 0x28

	public StyleSheet() { }

	public Style GetStyle(string key, bool searchParent = true) { }

}

