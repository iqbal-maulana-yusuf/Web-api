using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Web_Api.Dtos;
using Web_Api.Models;

namespace Web_Api.Interface
{
    public interface IStockRepository
    {
        Task<Stock> CreateAsync(Stock createModel);
        Task<List<Stock>> GetAllAsync();
        Task<Stock> GetByIdAsync(int id);
        Task<Stock> UpdateAsync(int id, Stock updateModel);
        Task<Stock> DeleteAsync(int id);
    }
}