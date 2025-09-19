using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoListApp.Domain.Common
{
    public abstract class AuditableEntity : BaseEntity
    {
        public DateTime CreatedAt { get; protected set; }
        public DateTime? ModifiedAt { get; protected set; }
        protected AuditableEntity() { }
        protected AuditableEntity(Guid id):base(id) { CreatedAt = DateTime.UtcNow; }
      


    }
}
