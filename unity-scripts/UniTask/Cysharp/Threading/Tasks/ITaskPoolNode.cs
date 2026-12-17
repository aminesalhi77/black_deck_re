namespace Cysharp.Threading.Tasks;

public interface ITaskPoolNode<T> where T : notnull
{
	ref T NextNode { get; }
}
