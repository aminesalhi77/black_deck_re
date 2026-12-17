namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
public class StorageService
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal StorageService <.cctor>b__15_0() { }

	}

	private static readonly Lazy<StorageService> _lazyInstance; //Field offset: 0x0
	private StorageData _storageData; //Field offset: 0x10
	private readonly string _fileName; //Field offset: 0x18
	private FileSystemService _fileSystemService; //Field offset: 0x20

	public static StorageService Instance
	{
		 get { } //Length: 120
	}

	public bool IsPremium
	{
		 get { } //Length: 28
		 set { } //Length: 32
	}

	public bool RateAppPopupWasShowed
	{
		 get { } //Length: 28
		 set { } //Length: 32
	}

	private static StorageService() { }

	private StorageService() { }

	public static StorageService get_Instance() { }

	public bool get_IsPremium() { }

	public bool get_RateAppPopupWasShowed() { }

	private void InitDataFromFile() { }

	public void Save() { }

	public void set_IsPremium(bool value) { }

	public void set_RateAppPopupWasShowed(bool value) { }

}

