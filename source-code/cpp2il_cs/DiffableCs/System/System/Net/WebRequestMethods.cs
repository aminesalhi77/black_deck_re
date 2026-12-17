namespace System.Net;

public static class WebRequestMethods
{
	internal static class File
	{
		public const string DownloadFile = "GET"; //Field offset: 0x0
		public const string UploadFile = "PUT"; //Field offset: 0x0

	}

	internal static class Ftp
	{
		public const string DownloadFile = "RETR"; //Field offset: 0x0
		public const string ListDirectory = "NLST"; //Field offset: 0x0
		public const string UploadFile = "STOR"; //Field offset: 0x0
		public const string DeleteFile = "DELE"; //Field offset: 0x0
		public const string AppendFile = "APPE"; //Field offset: 0x0
		public const string GetFileSize = "SIZE"; //Field offset: 0x0
		public const string UploadFileWithUniqueName = "STOU"; //Field offset: 0x0
		public const string MakeDirectory = "MKD"; //Field offset: 0x0
		public const string RemoveDirectory = "RMD"; //Field offset: 0x0
		public const string ListDirectoryDetails = "LIST"; //Field offset: 0x0
		public const string GetDateTimestamp = "MDTM"; //Field offset: 0x0
		public const string PrintWorkingDirectory = "PWD"; //Field offset: 0x0
		public const string Rename = "RENAME"; //Field offset: 0x0

	}

	internal static class Http
	{
		public const string Get = "GET"; //Field offset: 0x0
		public const string Connect = "CONNECT"; //Field offset: 0x0
		public const string Head = "HEAD"; //Field offset: 0x0
		public const string Put = "PUT"; //Field offset: 0x0
		public const string Post = "POST"; //Field offset: 0x0
		public const string MkCol = "MKCOL"; //Field offset: 0x0

	}


}

