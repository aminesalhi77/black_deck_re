namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildBossProgressChests : BaseElement
{
	[SerializeField]
	private Slider slider; //Field offset: 0x30
	[SerializeField]
	private RectTransform sliderRectTransform; //Field offset: 0x38
	[SerializeField]
	private TMP_Text scoreText; //Field offset: 0x40
	[SerializeField]
	private Transform leftChestPosition; //Field offset: 0x48
	[SerializeField]
	private Transform rightChestPosition; //Field offset: 0x50
	[SerializeField]
	private float sliderLeft; //Field offset: 0x58
	private ProgressChest _leftChest; //Field offset: 0x60
	private ProgressChest _rightChest; //Field offset: 0x68

	public GuildBossProgressChests() { }

	private ProgressChest AddChest(string chestName, Transform position) { }

	public virtual void ResetElement() { }

	public void Setup(IConfigGuildBossReward rewardConfig, long score) { }

}

