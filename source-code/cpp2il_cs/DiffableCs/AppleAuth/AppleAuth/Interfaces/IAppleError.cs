namespace AppleAuth.Interfaces;

[NullableContext(1)]
public interface IAppleError
{

	public int Code
	{
		 get { } //Length: 0
	}

	public string Domain
	{
		 get { } //Length: 0
	}

	public string LocalizedDescription
	{
		 get { } //Length: 0
	}

	public string LocalizedFailureReason
	{
		 get { } //Length: 0
	}

	public String[] LocalizedRecoveryOptions
	{
		 get { } //Length: 0
	}

	public string LocalizedRecoverySuggestion
	{
		 get { } //Length: 0
	}

	public int get_Code() { }

	public string get_Domain() { }

	public string get_LocalizedDescription() { }

	public string get_LocalizedFailureReason() { }

	public String[] get_LocalizedRecoveryOptions() { }

	public string get_LocalizedRecoverySuggestion() { }

}

