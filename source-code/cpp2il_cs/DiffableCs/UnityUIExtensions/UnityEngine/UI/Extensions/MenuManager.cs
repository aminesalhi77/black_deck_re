namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Menu Manager")]
[DisallowMultipleComponent]
[Nullable(0)]
[NullableContext(1)]
public class MenuManager : MonoBehaviour
{
	[CompilerGenerated]
	private static MenuManager <Instance>k__BackingField; //Field offset: 0x0
	[SerializeField]
	private Menu[] menuScreens; //Field offset: 0x20
	[SerializeField]
	private int startScreen; //Field offset: 0x28
	private Stack<Menu> menuStack; //Field offset: 0x30

	public static MenuManager Instance
	{
		[CompilerGenerated]
		 get { } //Length: 72
		[CompilerGenerated]
		 set { } //Length: 88
	}

	public Menu[] MenuScreens
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int StartScreen
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public MenuManager() { }

	public void CloseMenu(Menu menu) { }

	public void CloseTopMenu() { }

	public GameObject CreateInstance(string MenuName) { }

	public void CreateInstance(string MenuName, out GameObject menuInstance) { }

	[CompilerGenerated]
	public static MenuManager get_Instance() { }

	public Menu[] get_MenuScreens() { }

	public int get_StartScreen() { }

	private GameObject GetPrefab(string PrefabName) { }

	private void OnDestroy() { }

	public void OpenMenu(Menu menuInstance) { }

	[CompilerGenerated]
	public static void set_Instance(MenuManager value) { }

	public void set_MenuScreens(Menu[] value) { }

	public void set_StartScreen(int value) { }

	private void Start() { }

	private void Update() { }

}

