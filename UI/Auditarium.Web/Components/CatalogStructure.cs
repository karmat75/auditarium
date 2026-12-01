// SPDX-License-Identifier: MIT
using Auditarium.Bll.Features.Catalog;

namespace Auditarium.Web.Components;

public sealed class CatalogStructureNode(DocumentElementEditorItem element)
{
    public DocumentElementEditorItem Element { get; } = element;
    public List<CatalogStructureNode> Children { get; } = [];
}

public sealed record CatalogTreeView(IReadOnlyList<CatalogStructureNode> Nodes, long CatalogId, long? SelectedElementId);

public static class CatalogStructure
{
    public static bool TryCreate(IReadOnlyList<DocumentElementEditorItem> elements, out IReadOnlyList<CatalogStructureNode> roots)
    {
        var nodes = elements.OrderBy(element => element.SortOrder).ThenBy(element => element.ElementId)
            .Select(element => new CatalogStructureNode(element)).ToArray();
        var byId = nodes.ToDictionary(node => node.Element.ElementId);
        var rootNodes = new List<CatalogStructureNode>();
        foreach (var node in nodes)
        {
            if (node.Element.ParentElementId is not { } parentId) rootNodes.Add(node);
            else if (byId.TryGetValue(parentId, out var parent)) parent.Children.Add(node);
            else { roots = []; return false; }
        }

        var visited = 0;
        var pending = new Stack<CatalogStructureNode>(rootNodes);
        while (pending.TryPop(out var node))
        {
            visited++;
            foreach (var child in node.Children) pending.Push(child);
        }

        roots = rootNodes;
        return visited == nodes.Length;
    }
}
