using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Todo_Api.Contracts.Todos.Requests;
using Todo_Api.Mapping;
using Todo_Api.Services;
using TodoListApp.Application.Features.Todos.Commands.CreateTodo;
using TodoListApp.Application.Features.Todos.Commands.MarkAsDone;
using TodoListApp.Application.Features.Todos.Commands.UpdateDueDate;
using TodoListApp.Application.Features.Todos.Commands.UpdateTitle;
using TodoListApp.Application.Features.Todos.Commands.UpdateTodo;
using TodoListApp.Application.Features.Todos.Queries.GetTodosByUser;

namespace Todo_Api.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TodosController : ControllerBase
    {
        private readonly ISender _mediator;
        private readonly ICurrentUserService _currentUser;

        public TodosController(ISender mediator, ICurrentUserService currentUser)
        {
            _mediator = mediator;
            _currentUser = currentUser;
        }
        /// <summary>لیست تسک‌های کاربر</summary>
        [HttpGet("List")]
        [ProducesResponseType(typeof(IEnumerable<object>), StatusCodes.Status200OK)]
        public async Task<IActionResult> List(CancellationToken ct)
        {
            var items = await _mediator.Send(new GetTodosByUserQuery(_currentUser.GetUserId()), ct);
            var resp = items.Select(t => t.ToTodoResponse());
            return Ok(resp);

        }

        /// <summary>ایجاد تسک جدید</summary>

        [HttpPost("Create")]
        [ProducesResponseType(typeof(object), StatusCodes.Status201Created)]

        public async Task<IActionResult> Create([FromBody] CreateTodoRequest req, CancellationToken ct)
        {
            var id = await _mediator.Send(new CreateTodoCommand(
             OwnerId: _currentUser.GetUserId(),
            Title: req.Titel,
           Description: req.Description,
            DueDate: req.DueDate,
            CategoryId: req.CategoryId), ct);

            return CreatedAtAction(nameof(Create), new { id }, new { id });

        }

        ///// <summary>بروزرسانی عنوان تسک</summary>
        //[HttpPut("{id:guid}/title")]
        //[ProducesResponseType(StatusCodes.Status204NoContent)]
        //public async Task<IActionResult> UpdateTitle(Guid id, [FromBody] UpdateTitleRequest req, CancellationToken ct)
        //{
        //    await _mediator.Send(new UpdateTitleCommand(id, _currentUser.GetUserId(), req.Titel), ct);
        //    return NoContent();

        //}

        ///// <summary>بروزرسانی تاریخ موعد</summary>
        //[HttpPut("{id:guid}/due-date")]
        //[ProducesResponseType(StatusCodes.Status204NoContent)]
        //public async Task<IActionResult> UpdateDueDate(Guid id, [FromBody] UpdateDueDateRequest req, CancellationToken ct)
        //{
        //    await _mediator.Send(new UpdateDueDateCommand(id, _currentUser.GetUserId(), req.DueDate), ct);
        //    return NoContent();
        //}


        //برای اپدیت  چندین  مقدار 

        //idبرای todoid 
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTodo(Guid id, [FromBody] UpdateTodoCommand command)
        {
            if (id != command.TodoId)
                return BadRequest("The ID in the URL must match the ID in the body.");

            var ownerId = _currentUser.GetUserId();
            var updateCommand = command with { OwnerId = ownerId };

            await _mediator.Send(updateCommand);  // Unit, so no return value
            return Ok();  // Success response
        }


        ///// <summary>علامت‌گذاری تسک به عنوان انجام‌شده</summary>
        //[HttpPut("{id:guid}/done")]
        //[ProducesResponseType(StatusCodes.Status204NoContent)]
        //public async Task<IActionResult> MarkAsDone(Guid id, CancellationToken ct)
        //{
        //    await _mediator.Send(new MarkAsDoneCommand(id, _currentUser.GetUserId()), ct);
        //    return NoContent();
        //}
    }



}

