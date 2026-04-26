using Microsoft.AspNetCore.Mvc;
using NodePayload.Service;

namespace NodePayload.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NodesController : ControllerBase
    {
        private readonly NodeService _nodeService;

        public NodesController(NodeService nodeService)
        {
            _nodeService = nodeService;
        }

        [HttpGet]
        public IActionResult GetNodes()
        {
            var result = _nodeService.GetNodes(); 
            return Ok(result);                    
        }
    }
}