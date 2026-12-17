namespace System.ComponentModel.Design;

public interface ITypeResolutionService
{

	public string GetPathOfAssembly(AssemblyName name) { }

	public Type GetType(string name) { }

}

