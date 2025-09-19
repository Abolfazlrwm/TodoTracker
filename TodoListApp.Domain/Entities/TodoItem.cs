using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using TodoListApp.Domain.Common;
using TodoListApp.Domain.Enums;
using TodoListApp.Domain.Exceptions;

namespace TodoListApp.Domain.Entities
{
    public class TodoItem : AuditableEntity
    {
        public string Title { get; private set; }
        public string? Description { get; private set; }
        public TodoStatus Status { get; private set; }
        public DateOnly DueDate { get; private set; }

        // شناسه رویداد در تقویم خارجی (در صورت اتصال)
        public string? ExternalCalendarEventId { get; private set; }


        //Foreign keys
        public Guid OwnerId { get; private set; }
        public Guid CategoryId { get; private set; }
        public TodoItem(Guid id, string title, DateOnly dueDate, Guid ownerId, Guid categoryId) : base(id)
        {
            Title = title;
            DueDate = dueDate;
            OwnerId = ownerId;
            CategoryId = categoryId;
            Status = TodoStatus.ToDo; // وضعیت پیش‌فرض
        }

     
        private TodoItem() { }//EFبرای 
    }
}
   //public static TodoItem Create(string title, DateOnly dueDate, Guid ownerId)
        //{
        //    if (string.IsNullOrWhiteSpace(title))
        //        throw new ArgumentNullException("Title is required.", nameof(title));
        //    return new TodoItem(Guid.NewGuid(), title, dueDate, ownerId);
        //}
        //public void UpdateDetails(string newTitle, string? newDescription, DateOnly newDueDate)
        //{
        //    // ... validation ...
        //    Title = newTitle;
        //    Description = newDescription;
        //    DueDate = newDueDate;
        //    ModifiedAt = DateTime.UtcNow; // به‌روزرسانی تاریخ ویرایش
        //}


        ///// <summary>
        ///// Marks the task as completed.
        ///// </summary>

        //public void MarkAsComplete()
        //{
        //    // قانون کسب‌وکار: اگر از قبل تمام شده، کاری نکن
        //    if (Status == TodoStatus.Done) return;

        //    Status = TodoStatus.Done;
        //    ModifiedAt = DateTime.UtcNow;
        //}

        ///// <summary>
        ///// Reopens a completed or postponed task, setting its status back to ToDo
        ///// </summary>
        //public void Reopen()
        //{
        //    if (Status != TodoStatus.Done && Status != TodoStatus.Postponed)
        //    {
        //        // می‌توانیم یک استثناء سفارشی و گویاتر پرتاب کنیم
        //        throw new ArgumentNullException("Only completed or postponed tasks can be reopened.");
        //    }


        //    Status = TodoStatus.ToDo;
        //    ModifiedAt = DateTime.UtcNow;
        //}

        //// Sets the task status to InProgress.
        ///// </summary>
        //public void StartProgress()
        //{
        //    // قانون کسب‌وکار: یک کار تمام شده را نمی‌توان شروع کرد
        //    if (Status == TodoStatus.Done)
        //        throw new ArgumentNullException("Cannot start a completed task.");

        //    if (Status == TodoStatus.InProgress) return;

        //    Status = TodoStatus.InProgress;
        //    ModifiedAt = DateTime.UtcNow;
        //}

        ///// <summary>
        ///// Postpones the task to the next day.
        ///// </summary>
        //public void Postpone()
        //{
        //    if (Status == TodoStatus.Done)
        //        throw new ArgumentNullException("Cannot postpone a completed task.");

        //    DueDate = DueDate.AddDays(1);
        //    Status = TodoStatus.Postponed;
        //    ModifiedAt = DateTime.UtcNow;
        //}


        ///// <summary>
        ///// Changes the due date of the task.
        ///// </summary>
        //public void ChangeDueDate(DateOnly newDueDate)
        //{
        //    // قانون کسب‌وکار: تاریخ سررسید نمی‌تواند در گذشته باشد )
        //    if (newDueDate < DateOnly.FromDateTime(DateTime.Today))
        //        throw new ArgumentNullException("Due date cannot be in the past.");

        //    DueDate = newDueDate;
        //    ModifiedAt = DateTime.UtcNow;
        //}