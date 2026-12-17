namespace UnityEngine.Localization.Pseudo;

[Nullable(0)]
[NullableContext(1)]
public class CharacterSubstitutor : IPseudoLocalizationMethod, ISerializationCallbackReceiver
{
	[NullableContext(0)]
	private struct CharReplacement
	{
		public char original; //Field offset: 0x0
		public char replacement; //Field offset: 0x2

	}

	[NullableContext(0)]
	internal enum ListSelectionMethod
	{
		Random = 0,
		LoopFromPrevious = 1,
		LoopFromStart = 2,
	}

	[NullableContext(0)]
	internal enum SubstitutionMethod
	{
		ToUpper = 0,
		ToLower = 1,
		List = 2,
		Map = 3,
	}

	[SerializeField]
	private SubstitutionMethod m_SubstitutionMethod; //Field offset: 0x10
	[SerializeField]
	private ListSelectionMethod m_ListMode; //Field offset: 0x14
	[SerializeField]
	private List<CharReplacement> m_ReplacementsMap; //Field offset: 0x18
	[SerializeField]
	private List<Char> m_ReplacementList; //Field offset: 0x20
	internal int m_ReplacementsPosition; //Field offset: 0x28
	[CompilerGenerated]
	private Dictionary<Char, Char> <ReplacementMap>k__BackingField; //Field offset: 0x30

	public ListSelectionMethod ListMode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public SubstitutionMethod Method
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public List<Char> ReplacementList
	{
		 get { } //Length: 8
	}

	public private Dictionary<Char, Char> ReplacementMap
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public CharacterSubstitutor() { }

	public ListSelectionMethod get_ListMode() { }

	public SubstitutionMethod get_Method() { }

	public List<Char> get_ReplacementList() { }

	[CompilerGenerated]
	public Dictionary<Char, Char> get_ReplacementMap() { }

	private int GetRandomSeed(string input) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	internal char ReplaceCharFromMap(char value) { }

	public void set_ListMode(ListSelectionMethod value) { }

	public void set_Method(SubstitutionMethod value) { }

	[CompilerGenerated]
	private void set_ReplacementMap(Dictionary<Char, Char> value) { }

	public override void Transform(Message message) { }

	private void TransformFragment(WritableMessageFragment writableFragment) { }

}

