using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventMaster.Controllers
{
    [Route("api/client")]
    [ApiController]
    [Authorize(Roles = "Client, SuperAdmin")]
    public class ClientController : ControllerBase
    {
        
    }
}
