using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.StaticFiles;
using KooliProjekt.Application.Features.Cars;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace KooliProjekt.WebAPI.Controllers
{
    public class CarsController : AdminApiControllerBase
    {
        private readonly IMediator _mediator;

        public CarsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("get/{id}")]
        public async Task<IActionResult> Get(int id)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            var query = new GetCarQuery { Id = id };
            var result = await _mediator.Send(query);

            return Result(result);
        }

        [HttpGet("list/{page}/{pageSize}")]
        public async Task<IActionResult> List(int page, int pageSize)
        {
            var query = new ListCarsQuery
            {
                Page = page,
                PageSize = pageSize
            };
            var result = await _mediator.Send(query);

            return Result(result);
        }

        [HttpPost("save")]
        public async Task<IActionResult> Save([FromBody] SaveCarCommand command)
        {
            var result = await _mediator.Send(command);

            return Result(result);
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> Delete([FromBody] DeleteCarCommand command)
        {
            var result = await _mediator.Send(command);

            return Result(result);
        }

        [HttpPost("addfile/{carId}")]
        public async Task<IActionResult> AddFile(int carId, IFormFile file)
        {
            if (file == null)
            {
                return BadRequest("File is missing.");
            }

            using var inputStream = file.OpenReadStream();
            var command = new AddFileCommand
            {
                CarId = carId,
                FileName = file.FileName,
                InputStream = inputStream
            };

            var result = await _mediator.Send(command);

            return Result(result);
        }

        [HttpGet("listfiles/{carId}")]
        public async Task<IActionResult> ListFiles(int carId)
        {
            var result = await _mediator.Send(new ListFilesQuery { CarId = carId });

            return Result(result);
        }

        [HttpGet("getfile/{carId}/{fileName}")]
        public async Task<IActionResult> GetFile(int carId, string fileName)
        {
            var result = await _mediator.Send(new GetFileCommand { CarId = carId, FileName = fileName });
            if (result.HasErrors)
            {
                return Result(result);
            }

            if (result.Value == null)
            {
                return NotFound();
            }

            var contentTypeProvider = new FileExtensionContentTypeProvider();
            if (!contentTypeProvider.TryGetContentType(fileName, out var contentType))
            {
                contentType = "application/octet-stream";
            }

            return File(result.Value, contentType);
        }

        [HttpDelete("deletefile/{carId}/{fileName}")]
        public async Task<IActionResult> DeleteFile(int carId, string fileName)
        {
            var result = await _mediator.Send(new DeleteFileCommand { CarId = carId, FileName = fileName });

            return Result(result);
        }
    }
}
