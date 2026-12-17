using DG.Tweening;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "FightAnimationDataConfig", menuName = "ScriptableObject/Configs/FightAnimationDataConfig", order = 0)]
public class FightAnimationDataConfig : BaseConfig, IConfigFightAnimationData
{
	[SerializeField]
	[Header("Fight Animation")]
	[Header("Base attack")]
	private float speedForward_M;

	[SerializeField]
	private float speedBack_M;

	[Space]
	[SerializeField]
	private float scaleForward_M;

	[SerializeField]
	private float scaleBack_M;

	[SerializeField]
	[Space]
	private Ease easeForward_M;

	[SerializeField]
	private Ease easeBack_M;

	[SerializeField]
	[Header("Effect arrow")]
	private float speed_R;

	[SerializeField]
	private Ease ease_R;

	[Space]
	[SerializeField]
	private float scale_R;

	[SerializeField]
	private float scaleTimeForward_R;

	[SerializeField]
	private float scaleTimeBack_R;

	[SerializeField]
	private float scaleDelay_R;

	[Header("Target")]
	[SerializeField]
	private float scaleTarget;

	[SerializeField]
	private float scaleTimeTarget;

	[Space]
	[SerializeField]
	private float shakeTimeTarget;

	[SerializeField]
	private float shakePowerTarget;

	[SerializeField]
	private int shakeVibrateTarget;

	[Header("UI")]
	[SerializeField]
	private float shakeDurationUI;

	[SerializeField]
	private float shakeStrengthUI;

	[SerializeField]
	private int shakeVibrateUI;

	[Header("Guild Boss UI")]
	[SerializeField]
	private float guildBossShakeDurationUI;

	[SerializeField]
	private float guildBossShakeStrengthUI;

	[SerializeField]
	private int guildBossShakeVibrateUI;

	[SerializeField]
	private float guildBossShakeRandomnessUI;

	public float SpeedForward_M => 0f;

	public float SpeedBack_M => 0f;

	public float ScaleForward_M => 0f;

	public float ScaleBack_M => 0f;

	public Ease EaseForward_M => Ease.Unset;

	public Ease EaseBack_M => Ease.Unset;

	public float Speed_R => 0f;

	public Ease Ease_R => Ease.Unset;

	public float Scale_R => 0f;

	public float ScaleTimeForward_R => 0f;

	public float ScaleTimeBack_R => 0f;

	public float ScaleDelay_R => 0f;

	public float ScaleTarget => 0f;

	public float ScaleTimeTarget => 0f;

	public float ShakeTimeTarget => 0f;

	public float ShakePowerTarget => 0f;

	public int ShakeVibrateTarget => 0;

	public float ShakeDurationUI => 0f;

	public float ShakeStrengthUI => 0f;

	public int ShakeVibrateUI => 0;

	public float GuildBossShakeDurationUI => 0f;

	public float GuildBossShakeStrengthUI => 0f;

	public int GuildBossShakeVibrateUI => 0;

	public float GuildBossShakeRandomnessUI => 0f;
}
