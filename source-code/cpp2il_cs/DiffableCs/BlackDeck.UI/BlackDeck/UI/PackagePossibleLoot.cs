namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class PackagePossibleLoot : GameItem
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		[Nullable(0)]
		public string setId; //Field offset: 0x10

		public <>c__DisplayClass14_0() { }

		[NullableContext(0)]
		internal bool <SetEquipments>b__0(IConfigSetEquipment s) { }

	}

	[SerializeField]
	private GameObject equipmentState; //Field offset: 0x158
	[SerializeField]
	private GameObject textState; //Field offset: 0x160
	[SerializeField]
	private TMP_Text text; //Field offset: 0x168
	[SerializeField]
	private DownloadImage equipmentIcon; //Field offset: 0x170
	[SerializeField]
	private Image equipmentBorder; //Field offset: 0x178
	[SerializeField]
	private Image equipmentBackground; //Field offset: 0x180
	[SerializeField]
	private HorizontalLayoutGroup horizontalLayoutGroup; //Field offset: 0x188
	[SerializeField]
	private RectTransform iconRect; //Field offset: 0x190
	[SerializeField]
	private RectTransform textRect; //Field offset: 0x198
	private IFeatureEquipmentCollection _featureEquipmentCollection; //Field offset: 0x1A0
	private bool isGameItem; //Field offset: 0x1A8
	private IConfigSetEquipment _setEquipmentConfig; //Field offset: 0x1B0

	public PackagePossibleLoot() { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	public void SetEquipments(string setId, int minRank, int maxRank) { }

	public virtual void SetGameItem(IDataModelItem inItem, string text = "") { }

	public virtual void ShowInfo(CardInfoPage page = -1) { }

}

