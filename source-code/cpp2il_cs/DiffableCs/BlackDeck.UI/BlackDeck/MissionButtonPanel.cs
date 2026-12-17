namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class MissionButtonPanel : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDataModelMission, Int32> <>9__24_2; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		public static Func<IBaseWindow> <>9__25_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(2)]
		internal IBaseWindow <OnClick>b__25_0() { }

		[NullableContext(0)]
		internal int <OnMissionsChanged>b__24_2(IDataModelMission m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass24_0
	{
		public int tier; //Field offset: 0x10

		public <>c__DisplayClass24_0() { }

		internal bool <OnMissionsChanged>b__0(IDataModelMission m) { }

		internal bool <OnMissionsChanged>b__1(IDataModelMission m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass24_1
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IEnumerable<IDataModelMission> unsortedMissions; //Field offset: 0x10

		public <>c__DisplayClass24_1() { }

		[NullableContext(0)]
		internal int <OnMissionsChanged>b__3(IDataModelMission m) { }

	}

	[SerializeField]
	private DownloadImage icon; //Field offset: 0x30
	[SerializeField]
	private TextMeshProUGUI description; //Field offset: 0x38
	[SerializeField]
	private GameObject goldView; //Field offset: 0x40
	[SerializeField]
	private GameObject root; //Field offset: 0x48
	[SerializeField]
	private RectTransform rootPosition; //Field offset: 0x50
	[SerializeField]
	private float rootPositionYBase; //Field offset: 0x58
	[SerializeField]
	private float rootPositionY; //Field offset: 0x5C
	[SerializeField]
	private Image light; //Field offset: 0x60
	[Header("Shine Animation")]
	[SerializeField]
	private RectTransform shineMaskRect; //Field offset: 0x68
	[SerializeField]
	private RectTransform shineRect; //Field offset: 0x70
	[SerializeField]
	private Image shineImage; //Field offset: 0x78
	private IFeatureMissions _featureMissions; //Field offset: 0x80
	private IFeatureAlerts _featureAlerts; //Field offset: 0x88
	private IFeaturePlayer _featurePlayer; //Field offset: 0x90
	private Sequence _sequence; //Field offset: 0x98
	private Sequence _shineSequance; //Field offset: 0xA0
	private Sequence _shineFadeSequance; //Field offset: 0xA8
	private float _shineSpeed; //Field offset: 0xB0

	public MissionButtonPanel() { }

	private void LightAnimation() { }

	public void OnClick() { }

	public virtual void OnCreate() { }

	private void OnMissionsChanged() { }

	private void OnRankChanged(int rank) { }

	public virtual void ResetElement() { }

	public void Setup() { }

	private void ShineAnimation() { }

}

