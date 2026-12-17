namespace System.ComponentModel;

[DefaultMember("Item")]
public class MaskedTextProvider : ICloneable
{
	private enum CaseConversion
	{
		None = 0,
		ToLower = 1,
		ToUpper = 2,
	}

	private class CharDescriptor
	{
		public int MaskPosition; //Field offset: 0x10
		public CaseConversion CaseConversion; //Field offset: 0x14
		public CharType CharType; //Field offset: 0x18
		public bool IsAssigned; //Field offset: 0x1C

		public CharDescriptor(int maskPos, CharType charType) { }

		public virtual string ToString() { }

	}

	[Flags]
	private enum CharType
	{
		EditOptional = 1,
		EditRequired = 2,
		Separator = 4,
		Literal = 8,
		Modifier = 16,
	}

	private const char SPACE_CHAR = '\u20'; //Field offset: 0x0
	private const char DEFAULT_PROMPT_CHAR = '\u5F'; //Field offset: 0x0
	private const char NULL_PASSWORD_CHAR = '\u0'; //Field offset: 0x0
	private const bool DEFAULT_ALLOW_PROMPT = True; //Field offset: 0x0
	private const int INVALID_INDEX = -1; //Field offset: 0x0
	private const byte EDIT_ANY = 0; //Field offset: 0x0
	private const byte EDIT_UNASSIGNED = 1; //Field offset: 0x0
	private const byte EDIT_ASSIGNED = 2; //Field offset: 0x0
	private const bool FORWARD = True; //Field offset: 0x0
	private const bool BACKWARD = False; //Field offset: 0x0
	private static int s_ASCII_ONLY; //Field offset: 0x0
	private static int s_ALLOW_PROMPT_AS_INPUT; //Field offset: 0x4
	private static int s_INCLUDE_PROMPT; //Field offset: 0x8
	private static int s_INCLUDE_LITERALS; //Field offset: 0xC
	private static int s_RESET_ON_PROMPT; //Field offset: 0x10
	private static int s_RESET_ON_LITERALS; //Field offset: 0x14
	private static int s_SKIP_SPACE; //Field offset: 0x18
	private static Type s_maskTextProviderType; //Field offset: 0x20
	private BitVector32 _flagState; //Field offset: 0x10
	private StringBuilder _testString; //Field offset: 0x18
	private int _requiredCharCount; //Field offset: 0x20
	private int _requiredEditChars; //Field offset: 0x24
	private int _optionalEditChars; //Field offset: 0x28
	private char _passwordChar; //Field offset: 0x2C
	private char _promptChar; //Field offset: 0x2E
	private List<CharDescriptor> _stringDescriptor; //Field offset: 0x30
	[CompilerGenerated]
	private int <AssignedEditPositionCount>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly CultureInfo <Culture>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly string <Mask>k__BackingField; //Field offset: 0x48

	public bool AllowPromptAsInput
	{
		 get { } //Length: 100
	}

	public bool AsciiOnly
	{
		 get { } //Length: 100
	}

	public private int AssignedEditPositionCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public int AvailableEditPositionCount
	{
		 get { } //Length: 20
	}

	public CultureInfo Culture
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public static char DefaultPasswordChar
	{
		 get { } //Length: 8
	}

	public int EditPositionCount
	{
		 get { } //Length: 12
	}

	public IEnumerator EditPositions
	{
		 get { } //Length: 720
	}

	public bool IncludeLiterals
	{
		 get { } //Length: 100
		 set { } //Length: 116
	}

	public bool IncludePrompt
	{
		 get { } //Length: 100
		 set { } //Length: 116
	}

	public static int InvalidIndex
	{
		 get { } //Length: 8
	}

	public bool IsPassword
	{
		 get { } //Length: 16
		 set { } //Length: 128
	}

	public char Item
	{
		 get { } //Length: 180
	}

	public int LastAssignedPosition
	{
		 get { } //Length: 76
	}

	public int Length
	{
		 get { } //Length: 28
	}

	public string Mask
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool MaskCompleted
	{
		 get { } //Length: 16
	}

	public bool MaskFull
	{
		 get { } //Length: 24
	}

	public char PasswordChar
	{
		 get { } //Length: 8
		 set { } //Length: 256
	}

	public char PromptChar
	{
		 get { } //Length: 8
		 set { } //Length: 396
	}

	public bool ResetOnPrompt
	{
		 get { } //Length: 100
		 set { } //Length: 116
	}

	public bool ResetOnSpace
	{
		 get { } //Length: 100
		 set { } //Length: 116
	}

	public bool SkipLiterals
	{
		 get { } //Length: 100
		 set { } //Length: 116
	}

	private static MaskedTextProvider() { }

	public MaskedTextProvider(string mask, CultureInfo culture, bool allowPromptAsInput, char promptChar, char passwordChar, bool restrictToAscii) { }

	public MaskedTextProvider(string mask, CultureInfo culture, char passwordChar, bool allowPromptAsInput) { }

	public MaskedTextProvider(string mask, char passwordChar, bool allowPromptAsInput) { }

	public MaskedTextProvider(string mask) { }

	public MaskedTextProvider(string mask, CultureInfo culture) { }

	public MaskedTextProvider(string mask, bool restrictToAscii) { }

	public MaskedTextProvider(string mask, CultureInfo culture, bool restrictToAscii) { }

	public bool Add(string input) { }

	public bool Add(string input, out int testPosition, out MaskedTextResultHint resultHint) { }

	public bool Add(char input, out int testPosition, out MaskedTextResultHint resultHint) { }

	public bool Add(char input) { }

	public void Clear(out MaskedTextResultHint resultHint) { }

	public void Clear() { }

	public override object Clone() { }

	public int FindAssignedEditPositionFrom(int position, bool direction) { }

	public int FindAssignedEditPositionInRange(int startPosition, int endPosition, bool direction) { }

	public int FindEditPositionFrom(int position, bool direction) { }

	private int FindEditPositionInRange(int startPosition, int endPosition, bool direction, byte assignedStatus) { }

	public int FindEditPositionInRange(int startPosition, int endPosition, bool direction) { }

	public int FindNonEditPositionFrom(int position, bool direction) { }

	public int FindNonEditPositionInRange(int startPosition, int endPosition, bool direction) { }

	private int FindPositionInRange(int startPosition, int endPosition, bool direction, CharType charTypeFlags) { }

	public int FindUnassignedEditPositionFrom(int position, bool direction) { }

	public int FindUnassignedEditPositionInRange(int startPosition, int endPosition, bool direction) { }

	public bool get_AllowPromptAsInput() { }

	public bool get_AsciiOnly() { }

	[CompilerGenerated]
	public int get_AssignedEditPositionCount() { }

	public int get_AvailableEditPositionCount() { }

	[CompilerGenerated]
	public CultureInfo get_Culture() { }

	public static char get_DefaultPasswordChar() { }

	public int get_EditPositionCount() { }

	public IEnumerator get_EditPositions() { }

	public bool get_IncludeLiterals() { }

	public bool get_IncludePrompt() { }

	public static int get_InvalidIndex() { }

	public bool get_IsPassword() { }

	public char get_Item(int index) { }

	public int get_LastAssignedPosition() { }

	public int get_Length() { }

	[CompilerGenerated]
	public string get_Mask() { }

	public bool get_MaskCompleted() { }

	public bool get_MaskFull() { }

	public char get_PasswordChar() { }

	public char get_PromptChar() { }

	public bool get_ResetOnPrompt() { }

	public bool get_ResetOnSpace() { }

	public bool get_SkipLiterals() { }

	public static bool GetOperationResultFromHint(MaskedTextResultHint hint) { }

	private void Initialize() { }

	public bool InsertAt(string input, int position) { }

	public bool InsertAt(string input, int position, out int testPosition, out MaskedTextResultHint resultHint) { }

	public bool InsertAt(char input, int position, out int testPosition, out MaskedTextResultHint resultHint) { }

	public bool InsertAt(char input, int position) { }

	private bool InsertAtInt(string input, int position, out int testPosition, out MaskedTextResultHint resultHint, bool testOnly) { }

	private static bool IsAciiAlphanumeric(char c) { }

	private static bool IsAlphanumeric(char c) { }

	private static bool IsAscii(char c) { }

	private static bool IsAsciiLetter(char c) { }

	public bool IsAvailablePosition(int position) { }

	private static bool IsEditPosition(CharDescriptor charDescriptor) { }

	public bool IsEditPosition(int position) { }

	private static bool IsLiteralPosition(CharDescriptor charDescriptor) { }

	private static bool IsPrintableChar(char c) { }

	public static bool IsValidInputChar(char c) { }

	public static bool IsValidMaskChar(char c) { }

	public static bool IsValidPasswordChar(char c) { }

	public bool Remove(out int testPosition, out MaskedTextResultHint resultHint) { }

	public bool Remove() { }

	public bool RemoveAt(int startPosition, int endPosition) { }

	public bool RemoveAt(int startPosition, int endPosition, out int testPosition, out MaskedTextResultHint resultHint) { }

	public bool RemoveAt(int position) { }

	private bool RemoveAtInt(int startPosition, int endPosition, out int testPosition, out MaskedTextResultHint resultHint, bool testOnly) { }

	public bool Replace(char input, int position) { }

	public bool Replace(char input, int position, out int testPosition, out MaskedTextResultHint resultHint) { }

	public bool Replace(string input, int position) { }

	public bool Replace(string input, int position, out int testPosition, out MaskedTextResultHint resultHint) { }

	public bool Replace(string input, int startPosition, int endPosition, out int testPosition, out MaskedTextResultHint resultHint) { }

	public bool Replace(char input, int startPosition, int endPosition, out int testPosition, out MaskedTextResultHint resultHint) { }

	private void ResetChar(int testPosition) { }

	private void ResetString(int startPosition, int endPosition) { }

	public bool Set(string input, out int testPosition, out MaskedTextResultHint resultHint) { }

	public bool Set(string input) { }

	[CompilerGenerated]
	private void set_AssignedEditPositionCount(int value) { }

	public void set_IncludeLiterals(bool value) { }

	public void set_IncludePrompt(bool value) { }

	public void set_IsPassword(bool value) { }

	public void set_PasswordChar(char value) { }

	public void set_PromptChar(char value) { }

	public void set_ResetOnPrompt(bool value) { }

	public void set_ResetOnSpace(bool value) { }

	public void set_SkipLiterals(bool value) { }

	private void SetChar(char input, int position) { }

	private void SetChar(char input, int position, CharDescriptor charDescriptor) { }

	private void SetString(string input, int testPosition) { }

	private bool TestChar(char input, int position, out MaskedTextResultHint resultHint) { }

	private bool TestEscapeChar(char input, int position) { }

	private bool TestEscapeChar(char input, int position, CharDescriptor charDex) { }

	private bool TestSetChar(char input, int position, out MaskedTextResultHint resultHint) { }

	private bool TestSetString(string input, int position, out int testPosition, out MaskedTextResultHint resultHint) { }

	private bool TestString(string input, int position, out int testPosition, out MaskedTextResultHint resultHint) { }

	public string ToDisplayString() { }

	public virtual string ToString() { }

	public string ToString(bool ignorePasswordChar) { }

	public string ToString(int startPosition, int length) { }

	public string ToString(bool ignorePasswordChar, int startPosition, int length) { }

	public string ToString(bool includePrompt, bool includeLiterals) { }

	public string ToString(bool includePrompt, bool includeLiterals, int startPosition, int length) { }

	public string ToString(bool ignorePasswordChar, bool includePrompt, bool includeLiterals, int startPosition, int length) { }

	public bool VerifyChar(char input, int position, out MaskedTextResultHint hint) { }

	public bool VerifyEscapeChar(char input, int position) { }

	public bool VerifyString(string input, out int testPosition, out MaskedTextResultHint resultHint) { }

	public bool VerifyString(string input) { }

}

