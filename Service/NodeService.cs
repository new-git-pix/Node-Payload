using NodePayload.Data;
using NodePayload.Model;

namespace NodePayload.Service
{
    public class NodeService
    {
        private readonly AppDbContext _context; 

        public NodeService(AppDbContext context)
        {
            _context = context;
        }

        public List<NodeModel> GetNodes()
        {
            var allNodes = _context.Nodes.ToList();

            var lookup = allNodes
                .GroupBy(n => n.Id)
                .ToDictionary(g => g.Key, g => g.First());

            var rootNodes = new List<NodeModel>();

            foreach (var node in allNodes)
            {
                if (node.ParentId == null)
                {
                    rootNodes.Add(node);
                }
                else
                {
                    if (lookup.TryGetValue(node.ParentId.Value, out var parent))
                    {
                        if (parent.Id != node.Id)
                        {
                            parent.Children.Add(node);
                        }
                    }
                }
            }

            return rootNodes;
        }
    }
}