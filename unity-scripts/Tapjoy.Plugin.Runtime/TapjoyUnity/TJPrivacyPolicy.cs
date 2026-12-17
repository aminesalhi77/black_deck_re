namespace TapjoyUnity;

public sealed class TJPrivacyPolicy
{
	private TJPrivacyPolicy()
	{
	}

	public static TJPrivacyPolicy GetPrivacyPolicy()
	{
		return null;
	}

	public void SetSubjectToGDPR(TJStatus gdprApplicable)
	{
	}

	public TJStatus GetSubjectToGDPR()
	{
		return TJStatus.FALSE;
	}

	public void SetUserConsent(TJStatus consent)
	{
	}

	public TJStatus GetUserConsent()
	{
		return TJStatus.FALSE;
	}

	public void SetBelowConsentAge(TJStatus belowConsentAge)
	{
	}

	public TJStatus GetBelowConsentAge()
	{
		return TJStatus.FALSE;
	}

	public void SetUSPrivacy(string privacyPolicy)
	{
	}

	public string GetUSPrivacy()
	{
		return null;
	}
}
