using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoListApp.Domain.Entities;

namespace TodoListApp.Domain.Services.Interfaces
{
    public interface ICategoryDomainService
    {
        Category Create(Guid id, string name, Guid ownerId);
        void Rename(Category category, string newName);
  
    }
}
