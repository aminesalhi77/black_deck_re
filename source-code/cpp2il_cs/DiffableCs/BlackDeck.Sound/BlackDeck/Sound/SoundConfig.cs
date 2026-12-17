namespace BlackDeck.Sound;

[CreateAssetMenu(fileName = "SoundConfig", menuName = "ScriptableObject/Configs/SoundConfig", order = 0)]
internal class SoundConfig : ScriptableObject, IConfigSound, IAutoConfigurable
{
	[Header("Sound Setting")]
	[SerializeField]
	private float spamDelay; //Field offset: 0x18
	[Nullable(1)]
	[SerializeField]
	[Space]
	private List<AudioClip> clipsList; //Field offset: 0x20

	[Nullable(1)]
	public override IReadOnlyList<AudioClip> ClipsList
	{
		[NullableContext(1)]
		 get { } //Length: 8
	}

	public override float SpamDelay
	{
		 get { } //Length: 8
	}

	public SoundConfig() { }

	[NullableContext(1)]
	public override IReadOnlyList<AudioClip> get_ClipsList() { }

	public override float get_SpamDelay() { }

	public override void UpdateConfig(bool strict) { }

}

