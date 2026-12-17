namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class AutoUpgradeButton : MonoBehaviour
{
	[SerializeField]
	private EUpgradeOption upgradeOption; //Field offset: 0x20
	[SerializeField]
	private DefaultButton button; //Field offset: 0x28
	[SerializeField]
	private GameObject activeState; //Field offset: 0x30
	[SerializeField]
	private GameObject disableState; //Field offset: 0x38
	[SerializeField]
	private GameObject selectState; //Field offset: 0x40
	[CompilerGenerated]
	private Action<AutoUpgradeButton> OnClick; //Field offset: 0x48

	public event Action<AutoUpgradeButton> OnClick
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public bool IsActiveState
	{
		 get { } //Length: 28
		 set { } //Length: 108
	}

	public bool IsSelectedState
	{
		 set { } //Length: 32
	}

	public EUpgradeOption UpgradeOption
	{
		 get { } //Length: 8
	}

	public AutoUpgradeButton() { }

	[CompilerGenerated]
	public void add_OnClick(Action<AutoUpgradeButton> value) { }

	public void ClickHandler() { }

	public bool get_IsActiveState() { }

	public EUpgradeOption get_UpgradeOption() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public void remove_OnClick(Action<AutoUpgradeButton> value) { }

	public void set_IsActiveState(bool value) { }

	public void set_IsSelectedState(bool value) { }

}

