namespace BlackDeck.Time;

public class UpdateGuildShopSubTask : IUpdateEverySecondSubTask
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public IDataModelGuilds guildsData; //Field offset: 0x10

		public <>c__DisplayClass1_0() { }

		internal bool <Execute>b__0(IConfigGuildShopSlot s) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_1
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public KeyValuePair<String, Int64> slot; //Field offset: 0x10

		public <>c__DisplayClass1_1() { }

		internal bool <Execute>b__1(IConfigGuildShopSlot s) { }

	}


	public UpdateGuildShopSubTask() { }

	public override bool Check(UpdateEverySecondContext context) { }

	public override UniTask Execute(UpdateEverySecondContext context) { }

}

