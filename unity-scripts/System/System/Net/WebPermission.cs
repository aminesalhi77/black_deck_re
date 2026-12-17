using System.Collections;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Permissions;
using System.Text.RegularExpressions;

namespace System.Net;

[Serializable]
public sealed class WebPermission : CodeAccessPermission, IUnrestrictedPermission
{
	private bool m_noRestriction;

	[OptionalField]
	private bool m_UnrestrictedConnect;

	[OptionalField]
	private bool m_UnrestrictedAccept;

	private ArrayList m_connectList;

	private ArrayList m_acceptList;

	internal const string MatchAll = ".*";

	private static Regex s_MatchAllRegex;

	internal static Regex MatchAllRegex => null;

	public IEnumerator ConnectList => null;

	public IEnumerator AcceptList => null;

	public WebPermission(PermissionState state)
	{
	}

	internal WebPermission(bool unrestricted)
	{
	}

	public WebPermission()
	{
	}

	internal WebPermission(NetworkAccess access)
	{
	}

	public WebPermission(NetworkAccess access, Regex uriRegex)
	{
	}

	public WebPermission(NetworkAccess access, string uriString)
	{
	}

	internal WebPermission(NetworkAccess access, Uri uri)
	{
	}

	public void AddPermission(NetworkAccess access, string uriString)
	{
	}

	internal void AddPermission(NetworkAccess access, Uri uri)
	{
	}

	public void AddPermission(NetworkAccess access, Regex uriRegex)
	{
	}

	internal void AddAsPattern(NetworkAccess access, DelayedRegex uriRegexPattern)
	{
	}

	public bool IsUnrestricted()
	{
		return false;
	}

	public override IPermission Copy()
	{
		return null;
	}

	public override bool IsSubsetOf(IPermission target)
	{
		return false;
	}

	private static bool isSpecialSubsetCase(string regexToCheck, ArrayList permList)
	{
		return false;
	}

	public override IPermission Union(IPermission target)
	{
		return null;
	}

	public override IPermission Intersect(IPermission target)
	{
		return null;
	}

	public override void FromXml(SecurityElement securityElement)
	{
	}

	public override SecurityElement ToXml()
	{
		return null;
	}

	private static bool isMatchedURI(object uriToCheck, ArrayList uriPatternList)
	{
		return false;
	}

	private static void intersectList(ArrayList A, ArrayList B, ArrayList result)
	{
	}

	private static object intersectPair(object L, object R, out bool isUri)
	{
		isUri = default;
		return null;
	}
}
