using ChatGPT.Repository.IRepository;
using Microsoft.AspNetCore.Mvc;

namespace ChatGPT.Controllers
{
    [Route("api/Model")]
    [ApiController]
    public class ModelController : ControllerBase
    {
        private readonly IModelRepository _modelRepository;

        public ModelController(IModelRepository chatGPTRepository)
        {
            _modelRepository = chatGPTRepository;
        }

        [Route("ChatGPT")]
        [HttpGet]
        public async Task<ActionResult> GetAnswerChatGPT()
        {

            var answer = await _modelRepository.RequestChatGPT();

            if (answer != null)
            {
                return Ok(answer);
            }

            return BadRequest();

        }

        [Route("Gemini")]
        [HttpGet]
        public async Task<ActionResult> GetAnswerGemini()
        {

            var answer = await _modelRepository.RequestGemini();

            if (answer != null)
            {
                return Ok(answer);
            }

            return BadRequest();

        }

        [Route("Ollama")]
        [HttpGet]
        public async Task<ActionResult> GetAnswerOllama()
        {

            var answer = await _modelRepository.RequestOllama();

            if (answer != null)
            {
                return Ok(answer);
            }

            return BadRequest();

        }
    }
}
