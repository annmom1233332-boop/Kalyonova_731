using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CinemaSite.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CinemaSite.Pages.Screenings
{
    public class IndexModel : PageModel
    {
        private readonly CinemaDbContext _context;
        private const int PageSize = 5;

        public IndexModel(CinemaDbContext context)
        {
            _context = context;
        }

        public IList<Screening> Screenings { get; set; } = new List<Screening>();

        public SelectList HallFilterOptions { get; set; } = default!;

        [BindProperty(SupportsGet = true)]
        public string? SearchTitle { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? HallId { get; set; }

        [BindProperty(SupportsGet = true)]
        public DateTime? FromDate { get; set; }

        [BindProperty(SupportsGet = true)]
        public DateTime? ToDate { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SortOrder { get; set; }

        [BindProperty(SupportsGet = true)]
        public int PageNumber { get; set; } = 1;

        public int TotalPages { get; set; }

        public int TotalCount { get; set; }

        public string StartTimeSortParam =>
            SortOrder == "start_asc" ? "start_desc" : "start_asc";

        public string PriceSortParam =>
            SortOrder == "price_asc" ? "price_desc" : "price_asc";

        public string StartTimeArrow => SortOrder switch
        {
            "start_asc" => "▲",
            "start_desc" => "▼",
            _ => ""
        };

        public string PriceArrow => SortOrder switch
        {
            "price_asc" => "▲",
            "price_desc" => "▼",
            _ => ""
        };

        public async Task OnGetAsync()
        {
            var halls = await _context.Halls
                .AsNoTracking()
                .OrderBy(h => h.Name)
                .ToListAsync();

            HallFilterOptions = new SelectList(halls, "Id", "Name", HallId);

            IQueryable<Screening> query = _context.Screenings
                .Include(s => s.Hall)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(SearchTitle))
            {
                var term = SearchTitle.Trim();
                query = query.Where(s => EF.Functions.Like(s.MovieTitle, $"%{term}%"));
            }

            if (HallId.HasValue && HallId.Value > 0)
            {
                query = query.Where(s => s.HallId == HallId.Value);
            }

            if (FromDate.HasValue)
            {
                var startOfDay = FromDate.Value.Date;
                query = query.Where(s => s.StartTime >= startOfDay);
            }

            if (ToDate.HasValue)
            {
                var endOfDayExclusive = ToDate.Value.Date.AddDays(1);
                query = query.Where(s => s.StartTime < endOfDayExclusive);
            }

            query = SortOrder switch
            {
                "start_asc" => query.OrderBy(s => s.StartTime).ThenBy(s => s.Id),
                "start_desc" => query.OrderByDescending(s => s.StartTime).ThenBy(s => s.Id),
                "price_asc" => query.OrderBy(s => s.TicketPrice).ThenBy(s => s.Id),
                "price_desc" => query.OrderByDescending(s => s.TicketPrice).ThenBy(s => s.Id),
                _ => query.OrderBy(s => s.StartTime).ThenBy(s => s.Id)
            };

            TotalCount = await query.CountAsync();
            TotalPages = TotalCount == 0 ? 1 : (int)Math.Ceiling(TotalCount / (double)PageSize);

            if (PageNumber < 1)
            {
                PageNumber = 1;
            }
            else if (PageNumber > TotalPages)
            {
                PageNumber = TotalPages;
            }

            Screenings = await query
                .Skip((PageNumber - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();
        }
    }
}