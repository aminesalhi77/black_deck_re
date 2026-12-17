namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class LiveOpsRuleTableGrid : PoolElement
{
	private LiveOpsRuleGrid _liveOpsRuleGrid; //Field offset: 0x50
	private LiveOpsRuleItemUI _mergeRuleItem; //Field offset: 0x58
	private int _sectionsCount; //Field offset: 0x60

	public float GridSizeY
	{
		 get { } //Length: 48
	}

	public LiveOpsRuleItemUI MergeRuleItem
	{
		 get { } //Length: 8
	}

	public LiveOpsRuleTableGrid() { }

	public void AddSection() { }

	public float get_GridSizeY() { }

	public LiveOpsRuleItemUI get_MergeRuleItem() { }

	public virtual void ResetElement() { }

	public void SetLiveOpsRuleGrid(LiveOpsRuleGrid liveOpsRuleGrid) { }

	public void SetMergeItemLayoutParams() { }

	public void SetRuleMergeItem(LiveOpsRuleItemUI mergeRuleItem) { }

}

