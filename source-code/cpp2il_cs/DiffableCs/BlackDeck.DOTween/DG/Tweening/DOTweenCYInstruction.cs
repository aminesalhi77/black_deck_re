namespace DG.Tweening;

[Nullable(0)]
[NullableContext(1)]
public static class DOTweenCYInstruction
{
	[Nullable(0)]
	internal class WaitForCompletion : CustomYieldInstruction
	{
		private readonly Tween t; //Field offset: 0x10

		public virtual bool keepWaiting
		{
			 get { } //Length: 48
		}

		public WaitForCompletion(Tween tween) { }

		public virtual bool get_keepWaiting() { }

	}

	[Nullable(0)]
	internal class WaitForElapsedLoops : CustomYieldInstruction
	{
		private readonly Tween t; //Field offset: 0x10
		private readonly int elapsedLoops; //Field offset: 0x18

		public virtual bool keepWaiting
		{
			 get { } //Length: 64
		}

		public WaitForElapsedLoops(Tween tween, int elapsedLoops) { }

		public virtual bool get_keepWaiting() { }

	}

	[Nullable(0)]
	internal class WaitForKill : CustomYieldInstruction
	{
		private readonly Tween t; //Field offset: 0x10

		public virtual bool keepWaiting
		{
			 get { } //Length: 28
		}

		public WaitForKill(Tween tween) { }

		public virtual bool get_keepWaiting() { }

	}

	[Nullable(0)]
	internal class WaitForPosition : CustomYieldInstruction
	{
		private readonly Tween t; //Field offset: 0x10
		private readonly float position; //Field offset: 0x18

		public virtual bool keepWaiting
		{
			 get { } //Length: 88
		}

		public WaitForPosition(Tween tween, float position) { }

		public virtual bool get_keepWaiting() { }

	}

	[Nullable(0)]
	internal class WaitForRewind : CustomYieldInstruction
	{
		private readonly Tween t; //Field offset: 0x10

		public virtual bool keepWaiting
		{
			 get { } //Length: 96
		}

		public WaitForRewind(Tween tween) { }

		public virtual bool get_keepWaiting() { }

	}

	[Nullable(0)]
	internal class WaitForStart : CustomYieldInstruction
	{
		private readonly Tween t; //Field offset: 0x10

		public virtual bool keepWaiting
		{
			 get { } //Length: 52
		}

		public WaitForStart(Tween tween) { }

		public virtual bool get_keepWaiting() { }

	}


}

