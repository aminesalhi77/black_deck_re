namespace CodeStage.AntiCheat.Genuine.CodeHash;

[Nullable(0)]
[NullableContext(1)]
internal abstract class BaseWorker
{
	[CompilerGenerated]
	private HashGeneratorResult <Result>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <IsBusy>k__BackingField; //Field offset: 0x18

	public private bool IsBusy
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public private HashGeneratorResult Result
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	protected BaseWorker() { }

	protected override void Complete(HashGeneratorResult result) { }

	public override void Execute() { }

	[CompilerGenerated]
	public bool get_IsBusy() { }

	[CompilerGenerated]
	public HashGeneratorResult get_Result() { }

	[CompilerGenerated]
	private void set_IsBusy(bool value) { }

	[CompilerGenerated]
	private void set_Result(HashGeneratorResult value) { }

}

