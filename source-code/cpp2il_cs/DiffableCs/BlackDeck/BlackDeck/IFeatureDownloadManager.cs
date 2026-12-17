namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureDownloadManager : IFeature
{

	public event Action<String> OnDownloadComplete
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnDownloadComplete(Action<String> value) { }

	public void BoostPriority(string tag) { }

	public string GetTag(string spriteName) { }

	public bool IsDownloadGroup(string tag) { }

	[CompilerGenerated]
	public void remove_OnDownloadComplete(Action<String> value) { }

}

