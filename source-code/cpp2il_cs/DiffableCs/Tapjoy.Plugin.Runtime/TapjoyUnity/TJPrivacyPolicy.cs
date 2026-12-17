namespace TapjoyUnity;

[Nullable(0)]
[NullableContext(1)]
public sealed class TJPrivacyPolicy
{

	private TJPrivacyPolicy() { }

	public TJStatus GetBelowConsentAge() { }

	public static TJPrivacyPolicy GetPrivacyPolicy() { }

	public TJStatus GetSubjectToGDPR() { }

	public TJStatus GetUserConsent() { }

	public string GetUSPrivacy() { }

	public void SetBelowConsentAge(TJStatus belowConsentAge) { }

	public void SetSubjectToGDPR(TJStatus gdprApplicable) { }

	public void SetUserConsent(TJStatus consent) { }

	public void SetUSPrivacy(string privacyPolicy) { }

}

