namespace Crosstales.BWF.Provider;

public interface IProvider
{

	public bool isReady
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool get_isReady() { }

	public void Load() { }

	public void Save() { }

	public void set_isReady(bool value) { }

}

