namespace AppleAuth.Native;

[Nullable(0)]
[NullableContext(1)]
internal class AppleError : IAppleError, ISerializationCallbackReceiver
{
	public int _code; //Field offset: 0x10
	public string _domain; //Field offset: 0x18
	public string _localizedDescription; //Field offset: 0x20
	public String[] _localizedRecoveryOptions; //Field offset: 0x28
	public string _localizedRecoverySuggestion; //Field offset: 0x30
	public string _localizedFailureReason; //Field offset: 0x38

	public override int Code
	{
		 get { } //Length: 8
	}

	public override string Domain
	{
		 get { } //Length: 8
	}

	public override string LocalizedDescription
	{
		 get { } //Length: 8
	}

	public override string LocalizedFailureReason
	{
		 get { } //Length: 8
	}

	public override String[] LocalizedRecoveryOptions
	{
		 get { } //Length: 8
	}

	public override string LocalizedRecoverySuggestion
	{
		 get { } //Length: 8
	}

	public AppleError() { }

	public override int get_Code() { }

	public override string get_Domain() { }

	public override string get_LocalizedDescription() { }

	public override string get_LocalizedFailureReason() { }

	public override String[] get_LocalizedRecoveryOptions() { }

	public override string get_LocalizedRecoverySuggestion() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}

