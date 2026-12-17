using DG.Tweening;

namespace BlackDeck;

public interface IConfigFightAnimationData
{
	float SpeedForward_M { get; }

	float SpeedBack_M { get; }

	float ScaleForward_M { get; }

	float ScaleBack_M { get; }

	Ease EaseForward_M { get; }

	Ease EaseBack_M { get; }

	float Speed_R { get; }

	Ease Ease_R { get; }

	float Scale_R { get; }

	float ScaleTimeForward_R { get; }

	float ScaleTimeBack_R { get; }

	float ScaleDelay_R { get; }

	float ScaleTarget { get; }

	float ScaleTimeTarget { get; }

	float ShakeTimeTarget { get; }

	float ShakePowerTarget { get; }

	int ShakeVibrateTarget { get; }

	float ShakeDurationUI { get; }

	float ShakeStrengthUI { get; }

	int ShakeVibrateUI { get; }

	float GuildBossShakeDurationUI { get; }

	float GuildBossShakeStrengthUI { get; }

	int GuildBossShakeVibrateUI { get; }

	float GuildBossShakeRandomnessUI { get; }
}
