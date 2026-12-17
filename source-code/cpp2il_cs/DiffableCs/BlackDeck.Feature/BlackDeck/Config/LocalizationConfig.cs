namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "LocalizationConfig", menuName = "ScriptableObject/Localization/LocalizationConfig", order = 0)]
[Nullable(0)]
[NullableContext(1)]
public class LocalizationConfig : ScriptableObject
{
	[SerializeField]
	private DataSheet sheet; //Field offset: 0x18
	[SerializeField]
	private List<DataSheet> dataSheets; //Field offset: 0x20

	public IReadOnlyList<IDataSheet> DataSheets
	{
		 get { } //Length: 8
	}

	public string LocalizationContentsSheetID
	{
		 get { } //Length: 28
	}

	public string LocalizationTableId
	{
		 get { } //Length: 28
	}

	public LocalizationConfig() { }

	public IReadOnlyList<IDataSheet> get_DataSheets() { }

	public string get_LocalizationContentsSheetID() { }

	public string get_LocalizationTableId() { }

}

