using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SQLitePCL;
using Web_Api.Data;
using Web_Api.Interface;
using Web_Api.Models;

namespace Web_Api.Repository
{
    public class CommentRepository : ICommentRepository
    {
        private ApplicationDbContext? _context;
        public CommentRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<Comment>> GetAllAsync()
        {
            var commentModel = await _context!.Comments.ToListAsync();
            return commentModel;
        }

        public async Task<Comment> GetByIdAsync(int id)
        {
            var commentModel = await _context!.Comments.FirstOrDefaultAsync(s => s.Id == id);
            if (commentModel == null)
            {
                return null!;
            }
            return commentModel;

        }
    }
}