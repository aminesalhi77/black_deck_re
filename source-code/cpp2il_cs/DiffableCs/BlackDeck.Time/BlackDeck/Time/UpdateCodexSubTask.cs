namespace BlackDeck.Time;

public class UpdateCodexSubTask : IUpdateEverySecondSubTask
{
	[Nullable(1)]
	private readonly IFeatureCodex _featureCodex; //Field offset: 0x10

	[NullableContext(1)]
	public UpdateCodexSubTask(IFeatureCodex featureCodex) { }

	[CompilerGenerated]
	private bool <Check>b__2_0(IDataModelCard c) { }

	public override bool Check(UpdateEverySecondContext context) { }

	public override UniTask Execute(UpdateEverySecondContext context) { }

}

