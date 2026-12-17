namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TrophyRoadLevelBar : BaseElement
{
	[SerializeField]
	private TrophyRoadLevelItem nextLevelItem; //Field offset: 0x30
	[SerializeField]
	private DownloadImage progressCurrencyImage; //Field offset: 0x38
	[SerializeField]
	private TMP_Text levelProgressText; //Field offset: 0x40
	[SerializeField]
	private Slider defaultProgressSlider; //Field offset: 0x48
	[SerializeField]
	private Slider bonusProgressSlider; //Field offset: 0x50
	[SerializeField]
	private TrophyRoadColorElement[] trophyRoadColorElements; //Field offset: 0x58

	public TrophyRoadLevelBar() { }

	public virtual void ResetElement() { }

	public void Setup(IConfigTrophyRoad config, IDataModelMission nextRewardMission, int nextLevel, bool isCompleted) { }

}

