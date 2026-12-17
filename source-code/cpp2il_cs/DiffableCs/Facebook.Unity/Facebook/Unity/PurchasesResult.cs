namespace Facebook.Unity;

internal class PurchasesResult : ResultBase, IPurchasesResult, IResult
{
	[CompilerGenerated]
	private IList<Purchase> <Purchases>k__BackingField; //Field offset: 0x50

	public private override IList<Purchase> Purchases
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public PurchasesResult(ResultContainer resultContainer) { }

	[CompilerGenerated]
	public override IList<Purchase> get_Purchases() { }

	[CompilerGenerated]
	private void set_Purchases(IList<Purchase> value) { }

	public virtual string ToString() { }

}

