using System.Text;
using Microsoft.AspNetCore.Mvc;
using Wright.CodeAnatomy.DTOs;

namespace Wright.CodeAnatomy;

[ApiController]
[Route("anatomy")]
public class CodeAnatomyController : ControllerBase
{
    private readonly ICodeAnatomyService _codeAnatomyService;

    public CodeAnatomyController(ICodeAnatomyService codeAnatomyService)
    {
        _codeAnatomyService = codeAnatomyService;
    }

    [HttpPost("file/parse")]
    public async Task<ActionResult<FileSkeleton>> ParseSourceCode([FromQuery] string language)
    {
        using var reader = new StreamReader(Request.Body, Encoding.UTF8, leaveOpen: true);
        string rawBody = await reader.ReadToEndAsync(HttpContext.RequestAborted);

        try
        {
            return Ok(_codeAnatomyService.ParseSourceCode(rawBody, language));
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { error = exception.Message });
        }
        catch (KeyNotFoundException exception)
        {
            return BadRequest(new { error = exception.Message });
        }
    }
}
