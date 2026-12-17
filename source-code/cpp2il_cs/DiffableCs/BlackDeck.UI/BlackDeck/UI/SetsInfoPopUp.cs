namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SetsInfoPopUp : InfoPopUp
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<SetInfo, GameObject> <>9__10_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal GameObject <GetTapGameObjects>b__10_0(SetInfo s) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		[Nullable(0)]
		public string setId; //Field offset: 0x10

		public <>c__DisplayClass6_0() { }

		[NullableContext(0)]
		internal bool <Setup>b__0(IConfigSetEquipment s) { }

	}

	[SerializeField]
	private Transform setInfosRoot; //Field offset: 0x1B8
	private IFeatureEquipmentCollection _featureEquipmentCollection; //Field offset: 0x1C0
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x1C8
	private readonly List<SetInfo> _setInfos; //Field offset: 0x1D0
	private IDeckCard _deckCard; //Field offset: 0x1D8

	public SetsInfoPopUp() { }

	protected virtual void AfterClose() { }

	protected virtual void AfterOpen() { }

	protected virtual List<GameObject> GetTapGameObjects() { }

	private void OnCardDestroyed(string id) { }

	protected virtual void ResetWindow() { }

	public void Setup(IDeckCard deckCard, RectTransform rect) { }

	public void Setup(string setId, RectTransform rect) { }

}

