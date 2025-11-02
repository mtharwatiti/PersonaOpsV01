using Microsoft.AspNetCore.Mvc;
using OpenAI;
using PersonaOpsV01.Models;
using PersonaOpsV01.Services;
using System.Diagnostics;

namespace PersonaOpsV01.Controllers
{
    [ApiController,Route("PersonaOps")]
    public class PersonaOpsController : Controller
    {
        OpenAIService _service;
        public PersonaOpsController(OpenAIService service)
        {
            _service = service;            
        }

        [HttpPost("generate")]
        public async Task<IActionResult> Generate([FromBody] Persona req)
        {
            var sw = Stopwatch.StartNew();

            var systemPrompt = $"You are a {req.Prompt}. " +
                               $"Generate content based on the {req.PersonaName} " +
                               $"Respond strictly in JSON with fields: {{\"text\":\"...\"}}.";

            var (content, promptTokens) =
                await _service.GenerateChat(systemPrompt, req.Prompt);

            sw.Stop();

            var response = new PersonaResponse
            {
                PersonaName = req.PersonaName,
                ResponseJson = content.Trim(),
            };
            return Ok(response);
        }
    }
}
