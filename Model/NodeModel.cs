using NodePayload.Service;
namespace NodePayload.Model
{
    public class NodeModel
    {

        public int Id { get; set; }
        public int? ParentId { get; set; }  
        public List<NodeModel> Children { get; set; } = new List<NodeModel>();

    }
    


}
