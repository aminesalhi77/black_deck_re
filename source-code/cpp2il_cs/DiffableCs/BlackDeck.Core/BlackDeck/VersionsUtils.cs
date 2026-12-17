namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public static class VersionsUtils
{
	[Nullable(0)]
	private class BuildInfo
	{
		[CompilerGenerated]
		private string <BuildVersion>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private string <BuildBranch>k__BackingField; //Field offset: 0x18

		public private string BuildBranch
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public private string BuildVersion
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public BuildInfo(string text) { }

		[CompilerGenerated]
		public string get_BuildBranch() { }

		[CompilerGenerated]
		public string get_BuildVersion() { }

		[CompilerGenerated]
		private void set_BuildBranch(string value) { }

		[CompilerGenerated]
		private void set_BuildVersion(string value) { }

	}

	public static readonly Version VERSION_160; //Field offset: 0x0
	public static readonly Version VERSION_170; //Field offset: 0x8
	public static readonly Version VERSION_180; //Field offset: 0x10
	public static readonly Version VERSION_190; //Field offset: 0x18
	public static readonly Version VERSION_1100; //Field offset: 0x20
	public static readonly Version VERSION_1110; //Field offset: 0x28
	public static readonly Version VERSION_1120; //Field offset: 0x30
	public static readonly Version VERSION_1121; //Field offset: 0x38
	public static readonly Version VERSION_1130; //Field offset: 0x40
	public static readonly Version VERSION_1140; //Field offset: 0x48
	public static readonly Version VERSION_1150; //Field offset: 0x50
	public static readonly Version VERSION_1160; //Field offset: 0x58
	public static readonly Version VERSION_1170; //Field offset: 0x60
	public static readonly Version VERSION_1171; //Field offset: 0x68
	public static readonly Version VERSION_1180; //Field offset: 0x70
	public static readonly Version VERSION_1181; //Field offset: 0x78
	public static readonly Version VERSION_1190; //Field offset: 0x80
	public static readonly Version VERSION_1191; //Field offset: 0x88
	public static readonly Version VERSION_1192; //Field offset: 0x90
	public static readonly Version VERSION_1193; //Field offset: 0x98
	public static readonly Version VERSION_1194; //Field offset: 0xA0
	public static readonly Version VERSION_1200; //Field offset: 0xA8
	public static readonly Version VERSION_1201; //Field offset: 0xB0
	public static readonly Version VERSION_1202; //Field offset: 0xB8
	public static readonly Version VERSION_1203; //Field offset: 0xC0
	public static readonly Version VERSION_1210; //Field offset: 0xC8
	public static readonly Version VERSION_1211; //Field offset: 0xD0
	public static readonly Version VERSION_1220; //Field offset: 0xD8
	public static readonly Version VERSION_1221; //Field offset: 0xE0
	public static readonly Version VERSION_1222; //Field offset: 0xE8
	public static readonly Version VERSION_1230; //Field offset: 0xF0
	public static readonly Version VERSION_1231; //Field offset: 0xF8
	public static readonly Version VERSION_1232; //Field offset: 0x100
	public static readonly Version VERSION_1233; //Field offset: 0x108
	public static readonly Version VERSION_1234; //Field offset: 0x110
	public static readonly Version VERSION_1240; //Field offset: 0x118
	public static readonly Version VERSION_1250; //Field offset: 0x120
	public static readonly Version VERSION_1251; //Field offset: 0x128
	public static readonly Version VERSION_1252; //Field offset: 0x130
	public static readonly Version VERSION_1253; //Field offset: 0x138
	public static readonly Version VERSION_1254; //Field offset: 0x140
	public static readonly Version VERSION_1255; //Field offset: 0x148
	public static readonly Version VERSION_1260; //Field offset: 0x150
	public static readonly Version VERSION_1261; //Field offset: 0x158
	public static readonly Version VERSION_1262; //Field offset: 0x160
	public static readonly Version VERSION_1270; //Field offset: 0x168
	public static readonly Version VERSION_1275; //Field offset: 0x170
	public static readonly Version VERSION_1280; //Field offset: 0x178
	public static readonly Version VERSION_1281; //Field offset: 0x180
	public static readonly Version VERSION_1290; //Field offset: 0x188
	public static readonly Version VERSION_1291; //Field offset: 0x190
	public static readonly Version VERSION_1295; //Field offset: 0x198
	public static readonly Version VERSION_1296; //Field offset: 0x1A0
	public static readonly Version VERSION_1297; //Field offset: 0x1A8
	public static readonly Version VERSION_1300; //Field offset: 0x1B0
	public static readonly Version VERSION_1301; //Field offset: 0x1B8
	public static readonly Version VERSION_1305; //Field offset: 0x1C0
	public static readonly Version VERSION_1306; //Field offset: 0x1C8
	public static readonly Version VERSION_1307; //Field offset: 0x1D0
	public static readonly Version VERSION_1308; //Field offset: 0x1D8
	public static readonly Version VERSION_1309; //Field offset: 0x1E0
	public static readonly Version VERSION_1311; //Field offset: 0x1E8
	public static readonly Version VERSION_1320; //Field offset: 0x1F0
	public static readonly Version VERSION_1325; //Field offset: 0x1F8
	public static readonly Version VERSION_1326; //Field offset: 0x200
	public static readonly Version VERSION_1330; //Field offset: 0x208
	public static readonly Version VERSION_1334; //Field offset: 0x210
	public static readonly Version VERSION_1335; //Field offset: 0x218
	public static readonly Version VERSION_1336; //Field offset: 0x220
	public static readonly Version VERSION_1337; //Field offset: 0x228
	public static readonly Version VERSION_1340; //Field offset: 0x230
	public static readonly Version VERSION_1345; //Field offset: 0x238
	public static readonly Version VERSION_1346; //Field offset: 0x240
	public static readonly Version VERSION_1347; //Field offset: 0x248
	public static readonly Version VERSION_1350; //Field offset: 0x250
	public static readonly Version VERSION_1355; //Field offset: 0x258
	public static readonly Version VERSION_13512; //Field offset: 0x260
	[Nullable(2)]
	private static BuildInfo _buildInfo; //Field offset: 0x268
	public static readonly List<Version> TempVersions; //Field offset: 0x270
	private static int _buildVersionInt; //Field offset: 0x278
	public static Version AppVersion; //Field offset: 0x280

	public static string AppVersionFormatted
	{
		 get { } //Length: 208
	}

	public static string BuildBranch
	{
		 get { } //Length: 172
	}

	public static string BuildVersion
	{
		 get { } //Length: 172
	}

	public static int BuildVersionInt
	{
		 get { } //Length: 156
	}

	public static Version CodeVersion
	{
		 get { } //Length: 88
	}

	public static int NativeCodeVersion
	{
		 get { } //Length: 136
	}

	public static string VersionNumberString
	{
		 get { } //Length: 272
	}

	public static string VersionNumberUnderlineString
	{
		 get { } //Length: 272
	}

	private static VersionsUtils() { }

	public static string get_AppVersionFormatted() { }

	public static string get_BuildBranch() { }

	public static string get_BuildVersion() { }

	public static int get_BuildVersionInt() { }

	public static Version get_CodeVersion() { }

	public static int get_NativeCodeVersion() { }

	public static string get_VersionNumberString() { }

	public static string get_VersionNumberUnderlineString() { }

	private static BuildInfo InitBuildInfo() { }

	public static bool IsEqualToCurrent(string toCompare) { }

	public static bool IsVersionNewer(Version versionBase, Version versionCheck) { }

	public static bool IsVersionNewerOrSame(Version versionBase, Version versionCheck) { }

	public static bool IsVersionOlder(Version versionBase, Version versionCheck) { }

	public static bool IsVersionOlderOrSame(Version versionBase, Version versionCheck) { }

	public static bool IsVersionSame(Version versionBase, Version versionCheck) { }

}

