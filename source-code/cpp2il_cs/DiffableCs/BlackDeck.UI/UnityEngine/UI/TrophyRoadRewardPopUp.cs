namespace UnityEngine.UI;

public class TrophyRoadRewardPopUp : MissionRewardPopUp
{
	[Nullable(1)]
	[SerializeField]
	private DownloadImage rewardImage; //Field offset: 0x150

	public TrophyRoadRewardPopUp() { }

	protected virtual void OnOpen() { }

	public virtual void ResetElement() { }

}

