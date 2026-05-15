using Chatbot.Core.Config.Models;

namespace Chatbot.Core.Structs;

/// <summary>
/// Builds graph representations of configured keyword-to-response relationships.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class GraphBuilder
{
    public Graph BuildKeywordResponseGraph(KeywordConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);

        var graph = new Graph();
        var nodesByLabel = new Dictionary<string, GraphNode>(StringComparer.OrdinalIgnoreCase);

        foreach (var keyword in config.Keywords)
        {
            foreach (var phrase in GetKeywordPhrases(keyword))
            {
                var sourceNode = GetOrCreateNode(graph, nodesByLabel, phrase);

                foreach (var link in keyword.Links)
                {
                    var responseNode = GetOrCreateNode(graph, nodesByLabel, link.ResponseId);
                    sourceNode.Link(responseNode, link.Weight);
                }
            }
        }

        return graph;
    }

    private static IEnumerable<string> GetKeywordPhrases(KeywordDefinition keyword)
    {
        if (!string.IsNullOrWhiteSpace(keyword.Text))
            yield return NormalizeLabel(keyword.Text);

        foreach (var alias in keyword.Aliases)
        {
            if (!string.IsNullOrWhiteSpace(alias))
                yield return NormalizeLabel(alias);
        }
    }

    private static GraphNode GetOrCreateNode(
        Graph graph,
        Dictionary<string, GraphNode> nodesByLabel,
        string label)
    {
        label = NormalizeLabel(label);

        if (nodesByLabel.TryGetValue(label, out var existing))
            return existing;

        var node = new GraphNode(Guid.NewGuid().ToString(), label);
        nodesByLabel[label] = node;
        graph.AddNode(node);

        return node;
    }

    private static string NormalizeLabel(string value)
    {
        return value.Trim().ToLowerInvariant();
    }
}
