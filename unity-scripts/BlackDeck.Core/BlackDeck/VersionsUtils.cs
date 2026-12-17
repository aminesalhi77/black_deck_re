using System;
using System.Collections.Generic;

namespace BlackDeck;

public static class VersionsUtils
{
	private class BuildInfo
	{
		public string BuildVersion { get; private set; }

		public string BuildBranch { get; private set; }

		public BuildInfo(string text)
		{
		}
	}

	public static readonly Version VERSION_160;

	public static readonly Version VERSION_170;

	public static readonly Version VERSION_180;

	public static readonly Version VERSION_190;

	public static readonly Version VERSION_1100;

	public static readonly Version VERSION_1110;

	public static readonly Version VERSION_1120;

	public static readonly Version VERSION_1121;

	public static readonly Version VERSION_1130;

	public static readonly Version VERSION_1140;

	public static readonly Version VERSION_1150;

	public static readonly Version VERSION_1160;

	public static readonly Version VERSION_1170;

	public static readonly Version VERSION_1171;

	public static readonly Version VERSION_1180;

	public static readonly Version VERSION_1181;

	public static readonly Version VERSION_1190;

	public static readonly Version VERSION_1191;

	public static readonly Version VERSION_1192;

	public static readonly Version VERSION_1193;

	public static readonly Version VERSION_1194;

	public static readonly Version VERSION_1200;

	public static readonly Version VERSION_1201;

	public static readonly Version VERSION_1202;

	public static readonly Version VERSION_1203;

	public static readonly Version VERSION_1210;

	public static readonly Version VERSION_1211;

	public static readonly Version VERSION_1220;

	public static readonly Version VERSION_1221;

	public static readonly Version VERSION_1222;

	public static readonly Version VERSION_1230;

	public static readonly Version VERSION_1231;

	public static readonly Version VERSION_1232;

	public static readonly Version VERSION_1233;

	public static readonly Version VERSION_1234;

	public static readonly Version VERSION_1240;

	public static readonly Version VERSION_1250;

	public static readonly Version VERSION_1251;

	public static readonly Version VERSION_1252;

	public static readonly Version VERSION_1253;

	public static readonly Version VERSION_1254;

	public static readonly Version VERSION_1255;

	public static readonly Version VERSION_1260;

	public static readonly Version VERSION_1261;

	public static readonly Version VERSION_1262;

	public static readonly Version VERSION_1270;

	public static readonly Version VERSION_1275;

	public static readonly Version VERSION_1280;

	public static readonly Version VERSION_1281;

	public static readonly Version VERSION_1290;

	public static readonly Version VERSION_1291;

	public static readonly Version VERSION_1295;

	public static readonly Version VERSION_1296;

	public static readonly Version VERSION_1297;

	public static readonly Version VERSION_1300;

	public static readonly Version VERSION_1301;

	public static readonly Version VERSION_1305;

	public static readonly Version VERSION_1306;

	public static readonly Version VERSION_1307;

	public static readonly Version VERSION_1308;

	public static readonly Version VERSION_1309;

	public static readonly Version VERSION_1311;

	public static readonly Version VERSION_1320;

	public static readonly Version VERSION_1325;

	public static readonly Version VERSION_1326;

	public static readonly Version VERSION_1330;

	public static readonly Version VERSION_1334;

	public static readonly Version VERSION_1335;

	public static readonly Version VERSION_1336;

	public static readonly Version VERSION_1337;

	public static readonly Version VERSION_1340;

	public static readonly Version VERSION_1345;

	public static readonly Version VERSION_1346;

	public static readonly Version VERSION_1347;

	public static readonly Version VERSION_1350;

	public static readonly Version VERSION_1355;

	public static readonly Version VERSION_13512;

	private static BuildInfo? _buildInfo;

	public static readonly List<Version> TempVersions;

	private static int _buildVersionInt;

	public static Version AppVersion;

	public static Version CodeVersion => null;

	public static string VersionNumberString => null;

	public static string VersionNumberUnderlineString => null;

	public static string BuildVersion => null;

	public static string BuildBranch => null;

	public static int BuildVersionInt => 0;

	public static string AppVersionFormatted => null;

	public static int NativeCodeVersion => 0;

	private static BuildInfo InitBuildInfo()
	{
		return null;
	}

	public static bool IsEqualToCurrent(string toCompare)
	{
		return false;
	}

	public static bool IsVersionNewer(Version versionBase, Version versionCheck)
	{
		return false;
	}

	public static bool IsVersionNewerOrSame(Version versionBase, Version versionCheck)
	{
		return false;
	}

	public static bool IsVersionOlder(Version versionBase, Version versionCheck)
	{
		return false;
	}

	public static bool IsVersionOlderOrSame(Version versionBase, Version versionCheck)
	{
		return false;
	}

	public static bool IsVersionSame(Version versionBase, Version versionCheck)
	{
		return false;
	}
}
