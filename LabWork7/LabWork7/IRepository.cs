using System;
using System.Collections.Generic;
using System.Text;

namespace LabWork7
{
    public interface IRepository<T> where T: class
    {
        Task<T?> GetByIdAsync(int id);
        Task<IEnumerable<T?>> GetAllAsync();
        Task<int> AddAsync(T? entity);
        Task UpdateAsync(T? entity);
        Task DeleteAsync(int id); 
    }
}
