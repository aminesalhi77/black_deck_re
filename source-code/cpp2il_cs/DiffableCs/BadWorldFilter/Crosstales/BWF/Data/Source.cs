namespace Crosstales.BWF.Data;

[CreateAssetMenu(fileName = "New Source", menuName = "Bad Word Filter PRO/Source", order = 1000)]
[HelpURL("https://www.crosstales.com/media/data/assets/badwordfilter/api/class_crosstales_1_1_b_w_f_1_1_data_1_1_source.html")]
[Nullable(0)]
[NullableContext(1)]
public class Source : ScriptableObject
{
	[FormerlySerializedAs("Name")]
	[Header("Information")]
	[SerializeField]
	[Tooltip("Name of the source.")]
	private string sourceName; //Field offset: 0x18
	[FormerlySerializedAs("Culture")]
	[SerializeField]
	[Tooltip("Culture of the source (ISO 639-1).")]
	private string culture; //Field offset: 0x20
	[FormerlySerializedAs("Description")]
	[SerializeField]
	[Tooltip("Description for the source (optional).")]
	private string description; //Field offset: 0x28
	[FormerlySerializedAs("Icon")]
	[SerializeField]
	[Tooltip("Icon to represent the source (e.g. country flag, optional)")]
	private Sprite icon; //Field offset: 0x30
	[FormerlySerializedAs("URL")]
	[Header("Settings")]
	[SerializeField]
	[Tooltip("URL of a text file containing all regular expressions for this source. Add also the protocol-type ('http://', 'file://' etc.).")]
	private string url; //Field offset: 0x38
	[FormerlySerializedAs("Resource")]
	[SerializeField]
	[Tooltip("Text file containing all regular expressions for this source.")]
	private TextAsset resource; //Field offset: 0x40
	[SerializeField]
	[Tooltip("Indicates if the 'Resource' is used as fallback in case the URL could not be loaded.")]
	private bool isResourceFallback; //Field offset: 0x48
	[CompilerGenerated]
	private int <RegexCount>k__BackingField; //Field offset: 0x4C

	public string Culture
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string Description
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Sprite Icon
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool IsResourceFallback
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	public int RegexCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public TextAsset Resource
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string SourceName
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string URL
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Source() { }

	public virtual bool Equals(object obj) { }

	public string get_Culture() { }

	public string get_Description() { }

	public Sprite get_Icon() { }

	public bool get_IsResourceFallback() { }

	[CompilerGenerated]
	public int get_RegexCount() { }

	public TextAsset get_Resource() { }

	public string get_SourceName() { }

	public string get_URL() { }

	public virtual int GetHashCode() { }

	public void set_Culture(string value) { }

	public void set_Description(string value) { }

	public void set_Icon(Sprite value) { }

	public void set_IsResourceFallback(bool value) { }

	[CompilerGenerated]
	public void set_RegexCount(int value) { }

	public void set_Resource(TextAsset value) { }

	public void set_SourceName(string value) { }

	public void set_URL(string value) { }

	public virtual string ToString() { }

}

