using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace BlackDeck.Features;

public class CheatsRemoteConfigOverwrite : INotifyPropertyChanged
{
	[CompilerGenerated]
	private PropertyChangedEventHandler? m_PropertyChanged;

	[Category("RemoteConfigOverwrite")]
	public int RemoteConfigOverwriteId
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[Category("RemoteConfigOverwrite")]
	public string RemoteConfigOverwriteName => null;

	public event PropertyChangedEventHandler? PropertyChanged
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}
}
