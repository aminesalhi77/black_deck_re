namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "LocalizationSheet", menuName = "ScriptableObject/Localization/LocalizationSheet", order = 0)]
[Nullable(0)]
[NullableContext(1)]
public class LocalizationSheet : ScriptableObject, ILocalizationSheet
{
	[SerializeField]
	private bool isBuiltIn; //Field offset: 0x18
	[SerializeField]
	[Space]
	private List<LocalizationData> localizationData; //Field offset: 0x20

	public bool IsBuiltIn
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<ILocalizationData> LocalizationData
	{
		 get { } //Length: 8
	}

	public LocalizationSheet() { }

	public bool get_IsBuiltIn() { }

	public override IReadOnlyList<ILocalizationData> get_LocalizationData() { }

}

