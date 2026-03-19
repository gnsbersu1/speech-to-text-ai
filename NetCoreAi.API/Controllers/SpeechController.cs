namespace NetCoreAi.API.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using NetCoreAi.API;

    [ApiController]
    [Route("api/[controller]")]
    public class SpeechController : ControllerBase
    {
        private readonly SpeechService _service;

        public SpeechController(SpeechService service)
        {
            _service = service;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Dosya boş");

            var path = Path.GetTempFileName();

            using (var stream = new FileStream(path, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var result = await _service.ConvertSpeechToText(path);

            return Ok(result);
        }
    }
}