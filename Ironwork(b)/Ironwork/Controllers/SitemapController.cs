using Microsoft.AspNetCore.Mvc;
using Ironwork.Data;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Xml;

namespace Ironwork.Controllers
{
    [Route("sitemap.xml")]
    [ApiController]
    public class SitemapController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SitemapController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetSitemap()
        {
            var baseUrl = "http://localhost:4200/";
            var categories = await _context.Products
                .Select(p => p.Category)
                .Distinct()
                .ToListAsync();

            var sb = new StringBuilder();
            sb.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
            sb.AppendLine("<urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\">");

            // მთავარი გალერეის გვერდი
            sb.AppendLine($"  <url><loc>{baseUrl}</loc><priority>1.0</priority></url>");

            // თითოეული კატეგორიის გვერდი
            foreach (var cat in categories)
            {
                var encodedCat = Uri.EscapeDataString(cat);
                sb.AppendLine($"  <url><loc>{baseUrl}/{encodedCat}</loc><priority>0.8</priority></url>");
            }

            sb.AppendLine("</urlset>");

            return Content(sb.ToString(), "application/xml", Encoding.UTF8);
        }
    }
}