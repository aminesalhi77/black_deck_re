namespace Crosstales.Common.Util;

[Nullable(0)]
[NullableContext(1)]
public abstract class BaseConstants
{
	public const string ASSET_AUTHOR = "crosstales LLC"; //Field offset: 0x0
	public const int FACTOR_MB = 1048576; //Field offset: 0x0
	public const int FACTOR_GB = 1073741824; //Field offset: 0x0
	public const float FLOAT_32768 = 32768; //Field offset: 0x0
	public const float FLOAT_TOLERANCE = 0.0001; //Field offset: 0x0
	public const string FORMAT_TWO_DECIMAL_PLACES = "0.00"; //Field offset: 0x0
	public const string FORMAT_NO_DECIMAL_PLACES = "0"; //Field offset: 0x0
	public const string FORMAT_PERCENT = "0%"; //Field offset: 0x0
	public const bool DEFAULT_DEBUG = False; //Field offset: 0x0
	public const string PATH_DELIMITER_WINDOWS = "\"; //Field offset: 0x0
	public const string PATH_DELIMITER_UNIX = "/"; //Field offset: 0x0
	public const string ALPHABET_LATIN_UPPERCASE = "ABCDEFGHIJKLMNOPQRSTUVWXYZ"; //Field offset: 0x0
	public const string ALPHABET_LATIN_LOWERCASE = "abcdefghijklmnopqrstuvwxyz"; //Field offset: 0x0
	public const string ALPHABET_FRENCH_UPPERCASE = "ÀÂÄÆÇÈÉÊËÎÏÔŒÙÛÜ"; //Field offset: 0x0
	public const string ALPHABET_FRENCH_LOWERCASE = "àâäæçèéêëîïôœùûü"; //Field offset: 0x0
	public const string NUMBERS = "0123456789"; //Field offset: 0x0
	public const string PREFIX_HTTP = "http://"; //Field offset: 0x0
	public const string PREFIX_HTTPS = "https://"; //Field offset: 0x0
	public const int FACTOR_KB = 1024; //Field offset: 0x0
	public const string ASSET_TR = "https://assetstore.unity.com/packages/slug/61617?aid=1011lNGT"; //Field offset: 0x0
	private static Regex _regexLineEndings; //Field offset: 0x0
	public const string ASSET_TPB = "https://assetstore.unity.com/packages/slug/98714?aid=1011lNGT"; //Field offset: 0x0
	public const string ASSET_AUTHOR_URL = "https://www.crosstales.com"; //Field offset: 0x0
	public const string ASSET_CT_URL = "https://assetstore.unity.com/lists/crosstales-42213?aid=1011lNGT"; //Field offset: 0x0
	public const string ASSET_SOCIAL_DISCORD = "https://discord.gg/ZbZ2sh4"; //Field offset: 0x0
	public const string ASSET_SOCIAL_FACEBOOK = "https://www.facebook.com/crosstales/"; //Field offset: 0x0
	public const string ASSET_SOCIAL_TWITTER = "https://twitter.com/crosstales"; //Field offset: 0x0
	public const string ASSET_TPS = "https://assetstore.unity.com/packages/slug/60040?aid=1011lNGT"; //Field offset: 0x0
	public const string ASSET_SOCIAL_LINKEDIN = "https://www.linkedin.com/company/crosstales"; //Field offset: 0x0
	public const string ASSET_3P_PLAYMAKER = "https://assetstore.unity.com/packages/slug/368?aid=1011lNGT"; //Field offset: 0x0
	public const string ASSET_SOCIAL_YOUTUBE = "https://www.youtube.com/c/Crosstales"; //Field offset: 0x0
	public const string ASSET_3P_ROCKTOMATE = "https://assetstore.unity.com/packages/slug/156311?aid=1011lNGT"; //Field offset: 0x0
	public const string ASSET_RADIO = "https://assetstore.unity.com/packages/slug/32034?aid=1011lNGT"; //Field offset: 0x0
	public const string ASSET_OC = "https://assetstore.unity.com/packages/slug/74688?aid=1011lNGT"; //Field offset: 0x0
	public const string ASSET_FB = "https://assetstore.unity.com/packages/slug/98713?aid=1011lNGT"; //Field offset: 0x0
	public const string ASSET_DJ = "https://assetstore.unity.com/packages/slug/41993?aid=1011lNGT"; //Field offset: 0x0
	public const string ASSET_BWF = "https://assetstore.unity.com/packages/slug/26255?aid=1011lNGT"; //Field offset: 0x0
	public const string ASSET_3P_VOLUMETRIC_AUDIO = "https://assetstore.unity.com/packages/slug/17125?aid=1011lNGT"; //Field offset: 0x0
	public const string ASSET_RTV = "https://assetstore.unity.com/packages/slug/41068?aid=1011lNGT"; //Field offset: 0x0
	public const string ASSET_TB = "https://assetstore.unity.com/packages/slug/98711?aid=1011lNGT"; //Field offset: 0x0
	private static Regex _regexEmail; //Field offset: 0x8
	private static Regex _regexCreditCard; //Field offset: 0x10
	private static Regex _regexUrlWeb; //Field offset: 0x18
	private static Regex _regexIPAddress; //Field offset: 0x20
	private static Regex _regexInvalidChars; //Field offset: 0x28
	private static Regex _regexAlpha; //Field offset: 0x30
	private static Regex _regexCleanSpace; //Field offset: 0x38
	private static Regex _regexCleanTags; //Field offset: 0x40
	public static bool DEV_DEBUG; //Field offset: 0x48
	public static string TEXT_TOSTRING_START; //Field offset: 0x50
	public static string TEXT_TOSTRING_END; //Field offset: 0x58
	public static string TEXT_TOSTRING_DELIMITER; //Field offset: 0x60
	public static string TEXT_TOSTRING_DELIMITER_END; //Field offset: 0x68
	public static int PROCESS_KILL_TIME; //Field offset: 0x70
	public static string CMD_WINDOWS_PATH; //Field offset: 0x78
	public static bool SHOW_BWF_BANNER; //Field offset: 0x80
	public static bool SHOW_DJ_BANNER; //Field offset: 0x81
	public static bool SHOW_FB_BANNER; //Field offset: 0x82
	public static bool SHOW_OC_BANNER; //Field offset: 0x83
	public static bool SHOW_RADIO_BANNER; //Field offset: 0x84
	public static bool SHOW_RTV_BANNER; //Field offset: 0x85
	public static bool SHOW_TB_BANNER; //Field offset: 0x86
	public static bool SHOW_TPB_BANNER; //Field offset: 0x87
	public static bool SHOW_TPS_BANNER; //Field offset: 0x88
	public static bool SHOW_TR_BANNER; //Field offset: 0x89

	public static string APPLICATION_PATH
	{
		 get { } //Length: 196
	}

	public static string PREFIX_FILE
	{
		 get { } //Length: 132
	}

	public static Regex REGEX_ALPHANUMERIC
	{
		 get { } //Length: 196
	}

	public static Regex REGEX_CLEAN_SPACES
	{
		 get { } //Length: 196
	}

	public static Regex REGEX_CLEAN_TAGS
	{
		 get { } //Length: 196
	}

	public static Regex REGEX_CREDITCARD
	{
		 get { } //Length: 196
	}

	public static Regex REGEX_EMAIL
	{
		 get { } //Length: 196
	}

	public static Regex REGEX_INVALID_CHARS
	{
		 get { } //Length: 196
	}

	public static Regex REGEX_IP_ADDRESS
	{
		 get { } //Length: 196
	}

	public static Regex REGEX_LINEENDINGS
	{
		 get { } //Length: 204
	}

	public static Regex REGEX_URL_WEB
	{
		 get { } //Length: 196
	}

	private static BaseConstants() { }

	protected BaseConstants() { }

	public static string get_APPLICATION_PATH() { }

	public static string get_PREFIX_FILE() { }

	public static Regex get_REGEX_ALPHANUMERIC() { }

	public static Regex get_REGEX_CLEAN_SPACES() { }

	public static Regex get_REGEX_CLEAN_TAGS() { }

	public static Regex get_REGEX_CREDITCARD() { }

	public static Regex get_REGEX_EMAIL() { }

	public static Regex get_REGEX_INVALID_CHARS() { }

	public static Regex get_REGEX_IP_ADDRESS() { }

	public static Regex get_REGEX_LINEENDINGS() { }

	public static Regex get_REGEX_URL_WEB() { }

}

