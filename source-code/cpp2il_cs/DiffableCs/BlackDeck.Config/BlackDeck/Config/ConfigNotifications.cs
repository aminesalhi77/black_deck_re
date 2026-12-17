namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConfigNotifications", menuName = "ScriptableObject/ConfigNotifications", order = 103)]
[Nullable(0)]
[NullableContext(1)]
internal class ConfigNotifications : BaseConfig, IConfigNotifications
{
	[SerializeField]
	private ConfigNotification[] morningNotifications; //Field offset: 0x18
	[SerializeField]
	private ConfigNotification[] eveningNotifications; //Field offset: 0x20
	[SerializeField]
	private ConfigNotification[] timerNotifications; //Field offset: 0x28

	public override IEnumerable<IConfigNotification> AllNotifications
	{
		 get { } //Length: 84
	}

	public override IReadOnlyList<IConfigNotification> EveningNotifications
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IConfigNotification> MorningNotifications
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IConfigNotification> TimerNotifications
	{
		 get { } //Length: 8
	}

	public ConfigNotifications() { }

	public override IEnumerable<IConfigNotification> get_AllNotifications() { }

	public override IReadOnlyList<IConfigNotification> get_EveningNotifications() { }

	public override IReadOnlyList<IConfigNotification> get_MorningNotifications() { }

	public override IReadOnlyList<IConfigNotification> get_TimerNotifications() { }

}

