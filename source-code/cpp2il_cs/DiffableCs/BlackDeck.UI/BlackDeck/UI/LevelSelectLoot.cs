namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class LevelSelectLoot : PoolElement
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDataModelItem, IDataModelEquipment> <>9__33_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal IDataModelEquipment <SetupCampaignEquipments>b__33_0(IDataModelItem i) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass31_0
	{
		[Nullable(0)]
		public IDataModelEquipment equipment; //Field offset: 0x10
		[Nullable(0)]
		public LevelSelectLoot <>4__this; //Field offset: 0x18

		public <>c__DisplayClass31_0() { }

		internal void <SetupSetEquipment>g__Action|0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass33_0
	{
		[Nullable(0)]
		public List<IDataModelEquipment> equipments; //Field offset: 0x10
		public int stageId; //Field offset: 0x18
		[Nullable(0)]
		public LevelSelectLoot <>4__this; //Field offset: 0x20

		public <>c__DisplayClass33_0() { }

		internal void <SetupCampaignEquipments>g__Action|1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass34_0
	{
		[Nullable(0)]
		public string title; //Field offset: 0x10
		[Nullable(0)]
		public string textTooltip; //Field offset: 0x18
		[Nullable(0)]
		public LevelSelectLoot <>4__this; //Field offset: 0x20

		public <>c__DisplayClass34_0() { }

		internal void <SetupDungeonEquipments>g__Action|0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass35_0
	{
		[Nullable(0)]
		public ILootPackage package; //Field offset: 0x10
		[Nullable(0)]
		public LevelSelectLoot <>4__this; //Field offset: 0x18

		public <>c__DisplayClass35_0() { }

		internal void <SetupDungeonFragments>g__Action|0() { }

	}

	[SerializeField]
	private GameObject gameItemState; //Field offset: 0x50
	[SerializeField]
	private GameItem gameItem; //Field offset: 0x58
	[SerializeField]
	[Space]
	private GameObject setEquipmentState; //Field offset: 0x60
	[SerializeField]
	private RectTransform setEquipmentRect; //Field offset: 0x68
	[SerializeField]
	private DownloadImage setEquipmentIcon; //Field offset: 0x70
	[SerializeField]
	private Image setEquipmentBorder; //Field offset: 0x78
	[SerializeField]
	private Image setEquipmentBackground; //Field offset: 0x80
	[SerializeField]
	[Space]
	private GameObject customState; //Field offset: 0x88
	[SerializeField]
	private RectTransform customRect; //Field offset: 0x90
	[SerializeField]
	private DownloadImage customIcon; //Field offset: 0x98
	[SerializeField]
	private RectTransform customIconRect; //Field offset: 0xA0
	[SerializeField]
	private StaticButton customIconButton; //Field offset: 0xA8
	[SerializeField]
	private TMP_Text customIconText; //Field offset: 0xB0
	[SerializeField]
	private GameObject customIconTextState; //Field offset: 0xB8
	[SerializeField]
	private GameObject customSetState; //Field offset: 0xC0
	[SerializeField]
	private Image customSetFrame; //Field offset: 0xC8
	[SerializeField]
	private DownloadImage customSetIcon; //Field offset: 0xD0
	[SerializeField]
	private Image customShadowImage; //Field offset: 0xD8
	[SerializeField]
	private UIShadow customIconShadow; //Field offset: 0xE0
	[SerializeField]
	[Space]
	private Image limitImage; //Field offset: 0xE8
	[SerializeField]
	private TMP_Text titleText; //Field offset: 0xF0
	[SerializeField]
	private GameObject titleTextState; //Field offset: 0xF8
	[SerializeField]
	[Space]
	private float space; //Field offset: 0x100
	[SerializeField]
	private bool disableTextSize; //Field offset: 0x104
	private Action _action; //Field offset: 0x108
	private IFeaturePossibleLoot _featurePossibleLoot; //Field offset: 0x110

	public RectTransform CustomIconRect
	{
		 get { } //Length: 8
	}

	public LevelSelectLoot() { }

	private float AddWidth(float width, float addValue) { }

	public void EnableLimitImage(bool isEnable) { }

	public RectTransform get_CustomIconRect() { }

	public void OnButtonClick() { }

	public virtual void OnCreate() { }

	public void OnTap() { }

	public virtual void ResetElement() { }

	private void SetTitleText(string text) { }

	public void SetupCampaignEquipments(List<IDataModelItem> items, int stageId) { }

	public void SetupCustom(string spriteName, Action action, string iconText = null, Nullable<Color> frameColor = null, bool buttonEnable = true) { }

	public void SetupDungeonEquipments(List<IDataModelItem> items, string spriteName, string dungeonId, int level = -1) { }

	public void SetupDungeonFragments(IDataModelItem packageItem) { }

	public void SetupGameItem(IDataModelItem item, string text = null) { }

	public void SetupSetEquipment(IDataModelEquipment equipment, string text = null) { }

	private void UpdateWidth() { }

}

