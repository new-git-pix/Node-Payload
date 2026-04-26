using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NodePayload.Model
{
    [Table("Nodes")]
    public class NodeModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)] 
        public int Id { get; set; }

        public int? ParentId { get; set; }

        [NotMapped]
        public List<NodeModel> Children { get; set; } = new List<NodeModel>();
    }
}