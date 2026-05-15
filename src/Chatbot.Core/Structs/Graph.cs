namespace Chatbot.Core.Structs;

/// <summary>
/// Supports the chatbot application runtime.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class Graph
{
    public List<GraphNode> Nodes = [];

    public void AddNode(GraphNode node)
    {
        Nodes.Add(node);
    }

}