using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Web_Api.Data;
using Web_Api.Interface;
using Web_Api.Models;

namespace Web_Api.Repository
{
    public class StockRepository : IStockRepository
    {
        private ApplicationDbContext? _context;
        public StockRepository(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<Stock> CreateAsync(Stock createModel)
        {
            var stockModel = await _context!.Stocks.AddAsync(createModel);
            await _context.SaveChangesAsync();
            return createModel;
        }

        public async Task<Stock> DeleteAsync(int id)
        {
            var stockModel = await _context!.Stocks.FirstOrDefaultAsync(s => s.Id == id);
            if (stockModel == null)
            {
                return null!;
            }
            _context.Stocks.Remove(stockModel);
            await _context.SaveChangesAsync();

            return stockModel;
        }

        public async Task<List<Stock>> GetAllAsync()
        {
            var stockModel = await _context!.Stocks.ToListAsync();
            return stockModel;
        }

        public async Task<Stock> GetByIdAsync(int id)
        {
            var stockModel = await _context!.Stocks.FirstOrDefaultAsync(s => s.Id == id);
            if (stockModel == null)
            {
                return null!;
            }
            return stockModel;
        }

        public async Task<Stock> UpdateAsync(int id, Stock updateModel)
        {
            var stockModel = await _context!.Stocks.FirstOrDefaultAsync(s => s.Id == id);
            if (stockModel == null)
            {
                return null!;
            }

            stockModel.Symbol = updateModel.Symbol;
            stockModel.CompanyName = updateModel.CompanyName;
            stockModel.Purchase = updateModel.Purchase;
            stockModel.LastDiv = updateModel.LastDiv;
            stockModel.Industry = updateModel.Industry;
            stockModel.MarketCap = updateModel.MarketCap;

            await _context.SaveChangesAsync();

            return stockModel;
        }
    }
}