namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class BattleCardEffectInfoRow : PoolElement
{
	[CompilerGenerated]
	private struct <SetStrikethrough>d__21 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleCardEffectInfoRow <>4__this; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private int CARD_INFO_POP_UP_LIMIT; //Field offset: 0x4C
	[SerializeField]
	private DownloadImage cardImage; //Field offset: 0x50
	[SerializeField]
	private DownloadImage cardSquareImage; //Field offset: 0x58
	[SerializeField]
	private DownloadImage equipmentImage; //Field offset: 0x60
	[SerializeField]
	private BattleCardEffectIcon effectIcon; //Field offset: 0x68
	[SerializeField]
	private GameObject sourceButton; //Field offset: 0x70
	[SerializeField]
	private TMP_Text label; //Field offset: 0x78
	[SerializeField]
	private RectTransform strikethrough; //Field offset: 0x80
	[SerializeField]
	private Graphic strikethroughGraphics; //Field offset: 0x88
	[SerializeField]
	private Image foilImage; //Field offset: 0x90
	private IBattleCardEffectUIData _data; //Field offset: 0x98
	private IFeatureBattle _featureBattle; //Field offset: 0xA0
	private IFeatureGods _featureGods; //Field offset: 0xA8
	private IFeatureCardInfo _featureCardInfo; //Field offset: 0xB0

	public BattleCardEffectInfoRow() { }

	[CompilerGenerated]
	private bool <SetStrikethrough>b__21_0() { }

	private TMP_CharacterInfo GetCharInfoBefore(TMP_TextInfo textInfo, char referenceChar) { }

	private void HideCardInfoPopUps() { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	private void SetStrikeLabel(string strikeLocalizationKey, Color strikeColor) { }

	[AsyncStateMachine(typeof(<SetStrikethrough>d__21))]
	private UniTask SetStrikethrough() { }

	public void Setup(IBattleCardEffectUIData data) { }

	private void SetupLabel() { }

	public void ShowCardInfo() { }

	private void ShowCardInfoPopUp() { }

}

