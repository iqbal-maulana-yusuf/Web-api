using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Markup;
using Microsoft.AspNetCore.Mvc;
using Web_Api.Dtos;
using Web_Api.Interface;
using Web_Api.Mappers;
using Web_Api.Models;
using Web_Api.Repository;

namespace Web_Api.Controllers
{
    [Route("api/stock")]
    [ApiController]
    public class StockController : ControllerBase
    {
        private IStockRepository? _stockRepo;

        public StockController(IStockRepository stockRepo)
        {
            _stockRepo = stockRepo;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var stockModel = await _stockRepo!.GetAllAsync();
            var stockModelDto = stockModel.Select(s => s.ToStockDto());
            return Ok(stockModelDto);

        }

        [Route("{id}")]
        [HttpGet]

        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var stockModel = await _stockRepo!.GetByIdAsync(id);
            if (stockModel == null)
            {
                return NotFound("Data Not Found");
            }

            return Ok(stockModel.ToStockDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Stock createModel)
        {
            var stockModel = await _stockRepo!.CreateAsync(createModel);
            return Ok(stockModel.ToStockDto());
        }


        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> Update([FromBody] Stock updateStock, [FromRoute] int id)
        {
            var stockModel = await _stockRepo!.UpdateAsync(id, updateStock);
            if (stockModel == null)
            {
                return NotFound();
            }

            return Ok(updateStock.ToStockDto());
        }

        [Route("{id}")]
        [HttpDelete]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var stockModel = await _stockRepo!.DeleteAsync(id);
            if (stockModel == null)
            {
                return NotFound("Data Not Found");
            }
            return Ok("Seccess Deleted");
        }



    }
}