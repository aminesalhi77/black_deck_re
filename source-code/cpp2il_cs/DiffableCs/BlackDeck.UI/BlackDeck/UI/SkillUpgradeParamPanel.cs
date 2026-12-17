namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SkillUpgradeParamPanel : PoolElement
{
	[SerializeField]
	private GameObject selfGameObject; //Field offset: 0x50
	[SerializeField]
	private CanvasGroup normalState; //Field offset: 0x58
	[SerializeField]
	private CanvasGroup upgradeState; //Field offset: 0x60
	[SerializeField]
	[Space]
	private TMP_Text skillUpgradeParamText; //Field offset: 0x68
	[SerializeField]
	private TMP_Text oldValue; //Field offset: 0x70
	[SerializeField]
	private TMP_Text newValue; //Field offset: 0x78
	[SerializeField]
	private TMP_Text paramText; //Field offset: 0x80

	public SkillUpgradeParamPanel() { }

	public void Setup(IConfigAbilityBase ability, string title, string left, string right) { }

}

