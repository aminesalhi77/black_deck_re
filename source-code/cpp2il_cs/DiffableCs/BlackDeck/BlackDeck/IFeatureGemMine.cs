namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureGemMine : IFeature
{

	public event Action OnUpgraded
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnUpgraded(Action value) { }

	public bool CheckUpgrade() { }

	public void Collect() { }

	public int GetCapacity() { }

	public int GetCapacityAfterUpgrade() { }

	public int GetGemMineCount() { }

	public TimeSpan GetLeftTimeForGem() { }

	public int GetLevel() { }

	public int GetMaxLevel() { }

	public TimeSpan GetRegenTime() { }

	public TimeSpan GetRegenTimeAfterUpgrade() { }

	public int GetUpgradePrice() { }

	[CompilerGenerated]
	public void remove_OnUpgraded(Action value) { }

	public void Upgrade() { }

}

