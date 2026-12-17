//Type is in global namespace

[Nullable(0)]
[NullableContext(1)]
public class SayCatalogueRewardPrefab : MonoBehaviour
{
	private const string SAYCATALOGUE_REWARD = "SAYCATALOGUE_REWARD_UNITY"; //Field offset: 0x0
	private const string SOURCE_TYPE_BUTTON_REWARD = "button_reward"; //Field offset: 0x0
	private const string SOURCE_TYPE_BUTTON = "button"; //Field offset: 0x0
	private const string EVENT_CLICK = "sk_catalogue_click"; //Field offset: 0x0
	private const string EVENT_OFFER = "sk_catalogue_offer"; //Field offset: 0x0
	private const string EVENT_REWARD = "sk_catalogue_reward"; //Field offset: 0x0
	public static Action<String> CatalogueRewardUser; //Field offset: 0x0
	[SerializeField]
	private GameObject defaultSayCatalogue; //Field offset: 0x20
	[SerializeField]
	private GameObject rewardSayCatalogue; //Field offset: 0x28
	[SerializeField]
	private Button sayCatalogueButtonDefault; //Field offset: 0x30
	[SerializeField]
	private Button sayCatalogueButtonReward; //Field offset: 0x38
	[SerializeField]
	private Image rewardImage; //Field offset: 0x40
	[SerializeField]
	private Sprite rewardSprite; //Field offset: 0x48
	[SerializeField]
	private Text rewardLabel; //Field offset: 0x50
	[SerializeField]
	private string rewardText; //Field offset: 0x58

	public SayCatalogueRewardPrefab() { }

	private static int GetSayCatalogueReward() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OpenSayCatalogue() { }

	private void RewardUser(string placement) { }

	private void Start() { }

	private void UpdatePrefabState() { }

}

