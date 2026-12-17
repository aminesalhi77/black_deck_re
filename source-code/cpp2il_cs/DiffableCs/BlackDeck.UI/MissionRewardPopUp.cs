//Type is in global namespace

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class MissionRewardPopUp : BaseWindowWithData<MissionRewardPopUpData>, ISubWindow
{
	[SerializeField]
	private EffectScroll scroll; //Field offset: 0x120
	[SerializeField]
	private TextMeshProUGUI label; //Field offset: 0x128
	[SerializeField]
	private GameObject okButton; //Field offset: 0x130
	[SerializeField]
	private Transform lootParent; //Field offset: 0x138
	private IFeatureResources featureResources; //Field offset: 0x140
	private readonly List<LootItem> lootItems; //Field offset: 0x148

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public MissionRewardPopUp() { }

	private void GenerateLoot() { }

	public virtual WindowType get_WindowType() { }

	public void OnButtonClick() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

}

