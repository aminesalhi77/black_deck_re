namespace SRF.UI;

[AddComponentMenu("SRF/UI/Style Root")]
[ExecuteInEditMode]
[Nullable(0)]
[NullableContext(1)]
public sealed class StyleRoot : SRMonoBehaviour
{
	private StyleSheet _activeStyleSheet; //Field offset: 0x30
	public StyleSheet StyleSheet; //Field offset: 0x38

	public StyleRoot() { }

	public Style GetStyle(string key) { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnStyleSheetChanged() { }

	public void SetDirty() { }

	private void Update() { }

}

