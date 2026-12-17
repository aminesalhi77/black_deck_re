namespace BlackDeck;

public class LocalizationValidationResult
{
	[CompilerGenerated]
	private readonly bool <IsValid>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private readonly List<String> <Errors>k__BackingField; //Field offset: 0x18

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public List<String> Errors
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsValid
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public LocalizationValidationResult(bool isValid, List<String> errors) { }

	[CompilerGenerated]
	public List<String> get_Errors() { }

	[CompilerGenerated]
	public bool get_IsValid() { }

}

