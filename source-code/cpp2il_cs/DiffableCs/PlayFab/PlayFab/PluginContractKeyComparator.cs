namespace PlayFab;

public class PluginContractKeyComparator : EqualityComparer<PluginContractKey>
{

	public PluginContractKeyComparator() { }

	public virtual bool Equals(PluginContractKey x, PluginContractKey y) { }

	public virtual int GetHashCode(PluginContractKey obj) { }

}

