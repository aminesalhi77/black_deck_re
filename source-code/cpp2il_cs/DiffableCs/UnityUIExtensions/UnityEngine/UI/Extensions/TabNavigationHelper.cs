namespace UnityEngine.UI.Extensions;

[AddComponentMenu("Event/Extensions/Tab Navigation Helper")]
[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(EventSystem))]
public class TabNavigationHelper : MonoBehaviour
{
	private EventSystem _system; //Field offset: 0x20
	private Selectable StartingObject; //Field offset: 0x28
	private Selectable LastObject; //Field offset: 0x30
	[Tooltip("The path to take when user is tabbing through ui components.")]
	public Selectable[] NavigationPath; //Field offset: 0x38
	[Tooltip("Use the default Unity navigation system or a manual fixed order using Navigation Path")]
	public NavigationMode NavigationMode; //Field offset: 0x40
	[Tooltip("If True, this will loop the tab order from last to first automatically")]
	public bool CircularNavigation; //Field offset: 0x44

	public TabNavigationHelper() { }

	private void SelectDefaultObject(out Selectable next) { }

	private void selectGameObject(Selectable selectable) { }

	private void Start() { }

	public void Update() { }

}

