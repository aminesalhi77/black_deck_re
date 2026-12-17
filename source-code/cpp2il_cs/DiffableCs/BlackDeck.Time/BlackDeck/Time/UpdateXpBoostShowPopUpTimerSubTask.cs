namespace BlackDeck.Time;

public class UpdateXpBoostShowPopUpTimerSubTask : IUpdateEverySecondSubTask
{
	[Nullable(1)]
	private readonly IXPBoostFeature _xpBoostFeature; //Field offset: 0x10

	[NullableContext(1)]
	public UpdateXpBoostShowPopUpTimerSubTask(IXPBoostFeature xpBoostFeature) { }

	public override bool Check(UpdateEverySecondContext context) { }

	public override UniTask Execute(UpdateEverySecondContext context) { }

}

