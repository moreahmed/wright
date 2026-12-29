using System.Text;
using Microsoft.AspNetCore.Mvc;
using Wright.CodeAnatomy.DTOs;

namespace Wright.CodeAnatomy;

[ApiController]
[Route("anatomy")]
public class CodeAnatomyController : ControllerBase
{
    [HttpPost("file/parse")]
    public async Task<ActionResult<FileSkeleton>> ParseSourceCode()
    {
        try
        {
            using var reader = new StreamReader(Request.Body, Encoding.UTF8);
            string rawBody = await reader.ReadToEndAsync();
            
            return Ok();
        } catch (Exception exception)
        {
            return StatusCode(500, new {error = exception});
        }
    }
}