namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "FightAnimationDataConfig", menuName = "ScriptableObject/Configs/FightAnimationDataConfig", order = 0)]
public class FightAnimationDataConfig : BaseConfig, IConfigFightAnimationData
{
	[Header("Fight Animation")]
	[Header("Base attack")]
	[SerializeField]
	private float speedForward_M; //Field offset: 0x18
	[SerializeField]
	private float speedBack_M; //Field offset: 0x1C
	[SerializeField]
	[Space]
	private float scaleForward_M; //Field offset: 0x20
	[SerializeField]
	private float scaleBack_M; //Field offset: 0x24
	[SerializeField]
	[Space]
	private Ease easeForward_M; //Field offset: 0x28
	[SerializeField]
	private Ease easeBack_M; //Field offset: 0x2C
	[Header("Effect arrow")]
	[SerializeField]
	private float speed_R; //Field offset: 0x30
	[SerializeField]
	private Ease ease_R; //Field offset: 0x34
	[SerializeField]
	[Space]
	private float scale_R; //Field offset: 0x38
	[SerializeField]
	private float scaleTimeForward_R; //Field offset: 0x3C
	[SerializeField]
	private float scaleTimeBack_R; //Field offset: 0x40
	[SerializeField]
	private float scaleDelay_R; //Field offset: 0x44
	[Header("Target")]
	[SerializeField]
	private float scaleTarget; //Field offset: 0x48
	[SerializeField]
	private float scaleTimeTarget; //Field offset: 0x4C
	[SerializeField]
	[Space]
	private float shakeTimeTarget; //Field offset: 0x50
	[SerializeField]
	private float shakePowerTarget; //Field offset: 0x54
	[SerializeField]
	private int shakeVibrateTarget; //Field offset: 0x58
	[Header("UI")]
	[SerializeField]
	private float shakeDurationUI; //Field offset: 0x5C
	[SerializeField]
	private float shakeStrengthUI; //Field offset: 0x60
	[SerializeField]
	private int shakeVibrateUI; //Field offset: 0x64
	[Header("Guild Boss UI")]
	[SerializeField]
	private float guildBossShakeDurationUI; //Field offset: 0x68
	[SerializeField]
	private float guildBossShakeStrengthUI; //Field offset: 0x6C
	[SerializeField]
	private int guildBossShakeVibrateUI; //Field offset: 0x70
	[SerializeField]
	private float guildBossShakeRandomnessUI; //Field offset: 0x74

	public override Ease Ease_R
	{
		 get { } //Length: 8
	}

	public override Ease EaseBack_M
	{
		 get { } //Length: 8
	}

	public override Ease EaseForward_M
	{
		 get { } //Length: 8
	}

	public override float GuildBossShakeDurationUI
	{
		 get { } //Length: 8
	}

	public override float GuildBossShakeRandomnessUI
	{
		 get { } //Length: 8
	}

	public override float GuildBossShakeStrengthUI
	{
		 get { } //Length: 8
	}

	public override int GuildBossShakeVibrateUI
	{
		 get { } //Length: 8
	}

	public override float Scale_R
	{
		 get { } //Length: 8
	}

	public override float ScaleBack_M
	{
		 get { } //Length: 8
	}

	public override float ScaleDelay_R
	{
		 get { } //Length: 8
	}

	public override float ScaleForward_M
	{
		 get { } //Length: 8
	}

	public override float ScaleTarget
	{
		 get { } //Length: 8
	}

	public override float ScaleTimeBack_R
	{
		 get { } //Length: 8
	}

	public override float ScaleTimeForward_R
	{
		 get { } //Length: 8
	}

	public override float ScaleTimeTarget
	{
		 get { } //Length: 8
	}

	public override float ShakeDurationUI
	{
		 get { } //Length: 8
	}

	public override float ShakePowerTarget
	{
		 get { } //Length: 8
	}

	public override float ShakeStrengthUI
	{
		 get { } //Length: 8
	}

	public override float ShakeTimeTarget
	{
		 get { } //Length: 8
	}

	public override int ShakeVibrateTarget
	{
		 get { } //Length: 8
	}

	public override int ShakeVibrateUI
	{
		 get { } //Length: 8
	}

	public override float Speed_R
	{
		 get { } //Length: 8
	}

	public override float SpeedBack_M
	{
		 get { } //Length: 8
	}

	public override float SpeedForward_M
	{
		 get { } //Length: 8
	}

	public FightAnimationDataConfig() { }

	public override Ease get_Ease_R() { }

	public override Ease get_EaseBack_M() { }

	public override Ease get_EaseForward_M() { }

	public override float get_GuildBossShakeDurationUI() { }

	public override float get_GuildBossShakeRandomnessUI() { }

	public override float get_GuildBossShakeStrengthUI() { }

	public override int get_GuildBossShakeVibrateUI() { }

	public override float get_Scale_R() { }

	public override float get_ScaleBack_M() { }

	public override float get_ScaleDelay_R() { }

	public override float get_ScaleForward_M() { }

	public override float get_ScaleTarget() { }

	public override float get_ScaleTimeBack_R() { }

	public override float get_ScaleTimeForward_R() { }

	public override float get_ScaleTimeTarget() { }

	public override float get_ShakeDurationUI() { }

	public override float get_ShakePowerTarget() { }

	public override float get_ShakeStrengthUI() { }

	public override float get_ShakeTimeTarget() { }

	public override int get_ShakeVibrateTarget() { }

	public override int get_ShakeVibrateUI() { }

	public override float get_Speed_R() { }

	public override float get_SpeedBack_M() { }

	public override float get_SpeedForward_M() { }

}

