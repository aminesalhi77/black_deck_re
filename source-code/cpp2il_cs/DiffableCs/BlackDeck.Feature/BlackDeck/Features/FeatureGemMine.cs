namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureGemMine : FeatureBase, IFeatureGemMine, IFeature
{
	[CompilerGenerated]
	private Action OnUpgraded; //Field offset: 0x10
	private IFeatureTimer _featureTimer; //Field offset: 0x18

	public override event Action OnUpgraded
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public FeatureGemMine() { }

	[CompilerGenerated]
	public override void add_OnUpgraded(Action value) { }

	public override bool CheckUpgrade() { }

	public override void Collect() { }

	public override int GetCapacity() { }

	public override int GetCapacityAfterUpgrade() { }

	public override int GetGemMineCount() { }

	public override TimeSpan GetLeftTimeForGem() { }

	public override int GetLevel() { }

	public override int GetMaxLevel() { }

	public override TimeSpan GetRegenTime() { }

	public override TimeSpan GetRegenTimeAfterUpgrade() { }

	public override int GetUpgradePrice() { }

	private void InvokeOnUpgraded() { }

	public virtual void OnDispose() { }

	public virtual void OnInitialized() { }

	[CompilerGenerated]
	public override void remove_OnUpgraded(Action value) { }

	public override void Upgrade() { }

}

