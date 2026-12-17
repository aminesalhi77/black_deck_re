namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TowerMenuButton : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		public static Func<IBaseWindow> <>9__19_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(2)]
		internal IBaseWindow <OnClickTower>b__19_0() { }

	}

	private const string TowerKey = "TowerBTN"; //Field offset: 0x0
	[SerializeField]
	[Space]
	private Material grayScale; //Field offset: 0x20
	[SerializeField]
	[Space]
	private Color greyColor; //Field offset: 0x28
	[SerializeField]
	private Color whiteColor; //Field offset: 0x38
	[SerializeField]
	[Space]
	private List<Sprite> buttonBackgroundYellow; //Field offset: 0x48
	[SerializeField]
	private List<Sprite> buttonBackgroundGrey; //Field offset: 0x50
	[SerializeField]
	[Space]
	private RectTransform towerRect; //Field offset: 0x58
	[SerializeField]
	private ParticlePlay towerLight; //Field offset: 0x60
	[SerializeField]
	private TimerBarUI towerTimer; //Field offset: 0x68
	[SerializeField]
	private TMP_Text towerLabel; //Field offset: 0x70
	[SerializeField]
	private TMP_Text towerLock; //Field offset: 0x78
	[SerializeField]
	private Image towerIcon; //Field offset: 0x80
	[SerializeField]
	private List<Image> towerBackground; //Field offset: 0x88
	private IFeatureRank _featureRank; //Field offset: 0x90

	public TowerMenuButton() { }

	public void OnClickTower() { }

	public void ResetElement() { }

	private void SetState(bool state, Image icon, TMP_Text label, TMP_Text lockAt, List<Image> background = null, List<Sprite> spritesActive = null, List<Sprite> spritesDisable = null) { }

	public void Setup() { }

	private void ShowInfo(RectTransform rect, string id, IRankLock rank) { }

	public void UpdateStateTower() { }

}

