namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class CheatAddLootRequestHandler : DataHandlerBase<CheatAddLootRequest, CheatAddLootResult>
{
	[Nullable(0)]
	private class CheatLootConfig : IDataLootConfig
	{
		[CompilerGenerated]
		private int <Limit>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private LootMode <Mode>k__BackingField; //Field offset: 0x14
		[CompilerGenerated]
		private string <ParameterA>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private int <ParameterB>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private int <ParameterC>k__BackingField; //Field offset: 0x24

		public override int Limit
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public override LootMode Mode
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public override string ParameterA
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public override int ParameterB
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public override int ParameterC
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public CheatLootConfig() { }

		[CompilerGenerated]
		public override int get_Limit() { }

		[CompilerGenerated]
		public override LootMode get_Mode() { }

		[CompilerGenerated]
		public override string get_ParameterA() { }

		[CompilerGenerated]
		public override int get_ParameterB() { }

		[CompilerGenerated]
		public override int get_ParameterC() { }

		[CompilerGenerated]
		public void set_Limit(int value) { }

		[CompilerGenerated]
		public void set_Mode(LootMode value) { }

		[CompilerGenerated]
		public void set_ParameterA(string value) { }

		[CompilerGenerated]
		public void set_ParameterB(int value) { }

		[CompilerGenerated]
		public void set_ParameterC(int value) { }

	}


	public CheatAddLootRequestHandler() { }

	protected virtual bool HandleRequest(CheatAddLootRequest request, IDataRequestContext context) { }

}

