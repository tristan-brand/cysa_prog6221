namespace Chatbot.Core.Structs;

/// <summary>
/// Supports the chatbot application runtime.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class GraphNode(string id, string label)
{
    public string Id { get; } = id;
    public string Label { get; } = label;

    public Dictionary<GraphNode, int>? Neighbors { get; set; }


    public void Link(GraphNode neighbor, int weight)
    {
        Neighbors ??= [];
        if (Neighbors.ContainsKey(neighbor))
            Neighbors[neighbor] += weight;
        else
            Neighbors.Add(neighbor, weight);
    }

    public bool IsTargetNode()
    {
        return Neighbors != null && Neighbors.Count > 0;
    }
}