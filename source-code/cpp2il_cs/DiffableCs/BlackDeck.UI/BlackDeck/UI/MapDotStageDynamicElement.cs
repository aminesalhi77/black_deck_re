namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class MapDotStageDynamicElement : DynamicElement<MapDotStageUI, MapDotStage>
{
	private IFeaturePreBattleWindows _featurePreBattleWindows; //Field offset: 0x40
	private IFeaturePossibleLoot _featurePossibleLoot; //Field offset: 0x48
	private IFeatureCampaign _featureCampaign; //Field offset: 0x50
	[CompilerGenerated]
	private int <Index>k__BackingField; //Field offset: 0x58

	public private int Index
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public MapDotStageDynamicElement() { }

	[CompilerGenerated]
	public int get_Index() { }

	private void OnCampaignLockedTap() { }

	private void OnCampaignTap() { }

	private void OnDungeonLockedTap() { }

	private void OnDungeonTap() { }

	protected virtual void OnResetView(MapDotStageUI view) { }

	protected virtual void OnSetupView(MapDotStageUI view) { }

	public void PlayOpenFX(Action onComplete) { }

	[CompilerGenerated]
	private void set_Index(int value) { }

	private bool SetCampaignImage(MapDotStageUI stageUI, List<IReadOnlyList`1<IDataModelItem>> loots) { }

	public void UpdateView() { }

}

