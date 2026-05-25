namespace GitQuest.Application.Skills.Validation;

public sealed class SkillGraphValidator : ISkillGraphValidator
{
    public void EnsureAcyclic(IEnumerable<SkillDependencyEdge> dependencies)
    {
        var graph = dependencies
            .GroupBy(edge => edge.ParentSkillId)
            .ToDictionary(
                group => group.Key,
                group => group.Select(edge => edge.ChildSkillId).Distinct().ToArray());

        var states = new Dictionary<Guid, VisitState>();

        foreach (var nodeId in graph.Keys)
        {
            Visit(nodeId, graph, states);
        }
    }

    private static void Visit(
        Guid nodeId,
        IReadOnlyDictionary<Guid, Guid[]> graph,
        IDictionary<Guid, VisitState> states)
    {
        if (states.TryGetValue(nodeId, out var state))
        {
            if (state == VisitState.Visiting)
            {
                throw new InvalidOperationException("Skill dependencies cannot contain cycles.");
            }

            return;
        }

        states[nodeId] = VisitState.Visiting;

        if (graph.TryGetValue(nodeId, out var childIds))
        {
            foreach (var childId in childIds)
            {
                Visit(childId, graph, states);
            }
        }

        states[nodeId] = VisitState.Visited;
    }

    private enum VisitState
    {
        Visiting,
        Visited
    }
}
