namespace System.Net;

public sealed class WebPermission : CodeAccessPermission, IUnrestrictedPermission
{
	internal const string MatchAll = ".*"; //Field offset: 0x0
	private static Regex s_MatchAllRegex; //Field offset: 0x0
	private bool m_noRestriction; //Field offset: 0x10
	[OptionalField]
	private bool m_UnrestrictedConnect; //Field offset: 0x11
	[OptionalField]
	private bool m_UnrestrictedAccept; //Field offset: 0x12
	private ArrayList m_connectList; //Field offset: 0x18
	private ArrayList m_acceptList; //Field offset: 0x20

	public IEnumerator AcceptList
	{
		 get { } //Length: 768
	}

	public IEnumerator ConnectList
	{
		 get { } //Length: 768
	}

	internal static Regex MatchAllRegex
	{
		internal get { } //Length: 196
	}

	public WebPermission(PermissionState state) { }

	internal WebPermission(bool unrestricted) { }

	public WebPermission() { }

	internal WebPermission(NetworkAccess access) { }

	public WebPermission(NetworkAccess access, Regex uriRegex) { }

	public WebPermission(NetworkAccess access, string uriString) { }

	internal WebPermission(NetworkAccess access, Uri uri) { }

	internal void AddAsPattern(NetworkAccess access, DelayedRegex uriRegexPattern) { }

	public void AddPermission(NetworkAccess access, Regex uriRegex) { }

	public void AddPermission(NetworkAccess access, string uriString) { }

	internal void AddPermission(NetworkAccess access, Uri uri) { }

	public virtual IPermission Copy() { }

	public virtual void FromXml(SecurityElement securityElement) { }

	public IEnumerator get_AcceptList() { }

	public IEnumerator get_ConnectList() { }

	internal static Regex get_MatchAllRegex() { }

	public virtual IPermission Intersect(IPermission target) { }

	private static void intersectList(ArrayList A, ArrayList B, ArrayList result) { }

	private static object intersectPair(object L, object R, out bool isUri) { }

	private static bool isMatchedURI(object uriToCheck, ArrayList uriPatternList) { }

	private static bool isSpecialSubsetCase(string regexToCheck, ArrayList permList) { }

	public virtual bool IsSubsetOf(IPermission target) { }

	public override bool IsUnrestricted() { }

	public virtual SecurityElement ToXml() { }

	public virtual IPermission Union(IPermission target) { }

}

