using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Features.Public;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace KooliProjekt.WebAPI.Controllers
{
    // Toimingud, mida saab teha iga sisse loginud töötaja.
    // Kõik toimingud kasutavad ainult sisse loginud kasutaja andmeid või avalikke andmeid.
    public class PublicController : ApiControllerBase
    {
        private readonly IMediator _mediator;

        public PublicController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // Minu operatsioonid (soovi korral staatuse järgi, nt status=2 on tehtud tööde ajalugu)
        [HttpGet("MyOperations/{page}/{pageSize}")]
        public async Task<IActionResult> MyOperations(int page, int pageSize, [FromQuery] OperationStatus? status)
        {
            var query = new MyOperationsQuery
            {
                Page = page,
                PageSize = pageSize,
                Status = status
            };

            var result = await _mediator.Send(query);
            return Result(result);
        }

        // Minu tehtud tööde ajalugu
        [HttpGet("MyHistory/{page}/{pageSize}")]
        public async Task<IActionResult> MyHistory(int page, int pageSize)
        {
            var query = new MyOperationsQuery
            {
                Page = page,
                PageSize = pageSize,
                Status = OperationStatus.Done
            };

            var result = await _mediator.Send(query);
            return Result(result);
        }

        [HttpGet("MyOperation")]
        public async Task<IActionResult> MyOperation([FromQuery] MyOperationQuery query)
        {
            if (query.Id <= 0)
            {
                return NotFound();
            }

            var result = await _mediator.Send(query);
            return Result(result);
        }

        [HttpPost("ChangeOperationStatus")]
        public async Task<IActionResult> ChangeOperationStatus([FromBody] ChangeMyOperationStatusCommand command)
        {
            var result = await _mediator.Send(command);
            return Result(result);
        }

        // Lühike toiming: alusta tööga (Ootel -> Tegemisel)
        [HttpPost("StartOperation/{id}")]
        public async Task<IActionResult> StartOperation(int id)
        {
            var command = new ChangeMyOperationStatusCommand
            {
                Id = id,
                Status = OperationStatus.InProgress
            };

            var result = await _mediator.Send(command);
            return Result(result);
        }

        // Lühike toiming: märgi töö tehtuks, soovi korral koos maksumusega
        [HttpPost("CompleteOperation/{id}")]
        public async Task<IActionResult> CompleteOperation(int id, [FromQuery] decimal? cost)
        {
            var command = new ChangeMyOperationStatusCommand
            {
                Id = id,
                Status = OperationStatus.Done,
                Cost = cost
            };

            var result = await _mediator.Send(command);
            return Result(result);
        }

        [HttpGet("MyProfile")]
        public async Task<IActionResult> MyProfile()
        {
            var result = await _mediator.Send(new MyProfileQuery());
            return Result(result);
        }

        [HttpPost("UpdateMyProfile")]
        public async Task<IActionResult> UpdateMyProfile([FromBody] UpdateMyProfileCommand command)
        {
            var result = await _mediator.Send(command);
            return Result(result);
        }

        [HttpPost("ChangeMyPassword")]
        public async Task<IActionResult> ChangeMyPassword([FromBody] ChangeMyPasswordCommand command)
        {
            var result = await _mediator.Send(command);
            return Result(result);
        }

        // Autopargi autod (avalikud andmed)
        [HttpGet("Fleet/{page}/{pageSize}")]
        public async Task<IActionResult> Fleet(int page, int pageSize)
        {
            var query = new FleetQuery
            {
                Page = page,
                PageSize = pageSize
            };

            var result = await _mediator.Send(query);
            return Result(result);
        }
    }
}
