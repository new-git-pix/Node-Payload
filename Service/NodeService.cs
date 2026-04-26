using NodePayload.Model;

namespace NodePayload.Service
{
    public class NodeService
    {
        private List<NodeModel> GetFlatData()
        {
            return new List<NodeModel>
            {
                new NodeModel { Id = 2,  ParentId = null },
                new NodeModel { Id = 7,  ParentId = 2 },
                new NodeModel { Id = 5,  ParentId = 2 },
                new NodeModel { Id = 10, ParentId = 7 },
                new NodeModel { Id = 6,  ParentId = 7 },
                new NodeModel { Id = 9,  ParentId = 5 },
                new NodeModel { Id = 5,  ParentId = 6 },
                new NodeModel { Id = 11, ParentId = 6 },
                new NodeModel { Id = 4,  ParentId = 9 }
            };
        }

        public List<NodeModel> GetNodes()
        {
            var allNodes = GetFlatData();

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