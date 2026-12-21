using InteriorFinishAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Mime;

namespace InteriorFinishAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobParseController(IJobsRepository jobsRepository) : ControllerBase
    {
        [HttpGet]
        [Route("jobs")]
        public async Task<ActionResult> Get()
        {
            return Ok(await jobsRepository.TestDB());
        }
        [HttpPost]
        [Route("jobs")]
        [Consumes(MediaTypeNames.Multipart.FormData)]
        [Produces(MediaTypeNames.Application.Json)]
        public async Task<ActionResult> Post(string category, string material)
        {
            var result = await jobsRepository.GetByMaterial(category, material);
            if (result == null) { return BadRequest(result); }
            return new ObjectResult(JsonConvert.SerializeObject(result));
        }
    }
}
