using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.IO;
using u23582619_HW03.Models;

namespace u23582619_HW03.Controllers
{
    public class ReportsController : Controller
    {
        private readonly BikeStoresEntities db = new BikeStoresEntities();
        private string ReportsDir => Server.MapPath("~/App_Data/Reports");

        // GET: /Reports?dataset=top|month
        public async Task<ActionResult> Index(string dataset = "top")
        {
            Directory.CreateDirectory(ReportsDir);

            var vm = new ReportVM
            {
                Data = await GetDataAsync(dataset),
                Archive = GetArchive(),
                Dataset = dataset
            };
            return View(vm);
        }

        // Build dataset depending on selection
        private async Task<List<TopProductRow>> GetDataAsync(string dataset)
        {
            if (string.Equals(dataset, "month", StringComparison.OrdinalIgnoreCase))
            {
                // Sales by Month (using order_items count)
                var q = from oi in db.order_items
                        join o in db.orders on oi.order_id equals o.order_id
                        group oi by new { y = o.order_date.Year, m = o.order_date.Month } into g
                        orderby g.Key.y, g.Key.m
                        select new TopProductRow
                        {
                            product_name = (g.Key.y.ToString() + "-" + (g.Key.m < 10 ? "0" + g.Key.m : g.Key.m.ToString())), // label
                            brand_name = "Month",
                            Count = g.Sum(x => (int?)x.quantity) ?? 0
                        };
                return await q.ToListAsync();
            }
            else
            {
                // Top products by order count
                var q = from oi in db.order_items
                        join p in db.products on oi.product_id equals p.product_id
                        join b in db.brands on p.brand_id equals b.brand_id
                        group oi by new { p.product_name, b.brand_name } into g
                        orderby g.Count() descending
                        select new TopProductRow
                        {
                            product_name = g.Key.product_name,
                            brand_name = g.Key.brand_name,
                            Count = g.Count()
                        };
                return await q.Take(20).ToListAsync();
            }
        }

        // POST: /Reports/Save
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<ActionResult> Save(string filename, string fileType, string description, string dataset)
        {
            if (string.IsNullOrWhiteSpace(filename))
                filename = (string.Equals(dataset, "month", StringComparison.OrdinalIgnoreCase) ? "SalesByMonth_" : "TopProducts_")
                           + DateTime.Now.ToString("yyyyMMdd_HHmmss");

            var safe = Path.GetFileNameWithoutExtension(filename);
            Directory.CreateDirectory(ReportsDir);

            var data = await GetDataAsync(string.IsNullOrWhiteSpace(dataset) ? "top" : dataset);

            if (string.Equals(fileType, "csv", StringComparison.OrdinalIgnoreCase))
            {
                var path = Path.Combine(ReportsDir, safe + ".csv");
                var lines = new List<string> { "Label,Brand/Group,Count" };
                lines.AddRange(data.Select(d => $"{Csv(d.product_name)},{Csv(d.brand_name)},{d.Count}"));
                System.IO.File.WriteAllLines(path, lines);
                WriteDescription(path, description);
            }
            else
            {
                var path = Path.Combine(ReportsDir, safe + ".html");
                var title = string.Equals(dataset, "month", StringComparison.OrdinalIgnoreCase) ? "Sales by Month" : "Top Products Report";
                var html = RenderHtmlReport(data, title);
                System.IO.File.WriteAllText(path, html);
                WriteDescription(path, description);
            }

            return RedirectToAction("Index", new { dataset = dataset ?? "top" });
        }

        // GET: /Reports/Download?file=...
        public ActionResult Download(string file)
        {
            if (string.IsNullOrWhiteSpace(file)) return RedirectToAction("Index");
            var full = Path.Combine(ReportsDir, Path.GetFileName(file));
            if (!System.IO.File.Exists(full)) return RedirectToAction("Index");

            var mime = file.EndsWith(".csv", StringComparison.OrdinalIgnoreCase) ? "text/csv" : "text/html";
            return File(full, mime, Path.GetFileName(full));
        }

        // POST: /Reports/Delete
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Delete(string file, string dataset)
        {
            if (!string.IsNullOrWhiteSpace(file))
            {
                var full = Path.Combine(ReportsDir, Path.GetFileName(file));
                if (System.IO.File.Exists(full)) System.IO.File.Delete(full);

                var sidecar = full + ".json";
                if (System.IO.File.Exists(sidecar)) System.IO.File.Delete(sidecar);
            }
            return RedirectToAction("Index", new { dataset = dataset ?? "top" });
        }

        // POST: /Reports/UpdateNote
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult UpdateNote(string file, string description, string dataset)
        {
            if (!string.IsNullOrWhiteSpace(file))
            {
                var full = Path.Combine(ReportsDir, Path.GetFileName(file));
                if (System.IO.File.Exists(full))
                {
                    WriteDescription(full, description);
                }
            }
            return RedirectToAction("Index", new { dataset = dataset ?? "top" });
        }

        // --------- helpers ----------
        private static string Csv(string s) => "\"" + (s ?? "").Replace("\"", "\"\"") + "\"";

        private string RenderHtmlReport(IEnumerable<TopProductRow> rows, string title)
        {
            var tableRows = string.Join("", rows.Select(r =>
                $"<tr><td>{HttpUtility.HtmlEncode(r.product_name)}</td><td>{HttpUtility.HtmlEncode(r.brand_name)}</td><td>{r.Count}</td></tr>"));
            return $@"<!DOCTYPE html>
<html><head><meta charset='utf-8'><title>{HttpUtility.HtmlEncode(title)}</title>
<style>body{{font-family:Segoe UI,Arial}} table{{border-collapse:collapse;width:100%}} th,td{{border:1px solid #ddd;padding:8px}} th{{background:#f4f4f4}}</style>
</head><body>
<h2>{HttpUtility.HtmlEncode(title)}</h2>
<table><thead><tr><th>Label</th><th>Brand/Group</th><th>Count</th></tr></thead><tbody>{tableRows}</tbody></table>
<p>Generated: {DateTime.Now}</p>
</body></html>";
        }

        private List<ArchivedFile> GetArchive()
        {
            var files = Directory.GetFiles(ReportsDir)
                                 .Where(f => f.EndsWith(".csv", StringComparison.OrdinalIgnoreCase) || f.EndsWith(".html", StringComparison.OrdinalIgnoreCase))
                                 .Select(f => new ArchivedFile
                                 {
                                     Name = Path.GetFileName(f),
                                     Description = ReadDescription(f)
                                 })
                                 .OrderByDescending(a => a.Name)
                                 .ToList();
            return files;
        }

        private string ReadDescription(string mainFilePath)
        {
            var json = mainFilePath + ".json";
            if (!System.IO.File.Exists(json)) return "";
            try
            {
                // trivial parse: {"description":"..."}
                var text = System.IO.File.ReadAllText(json);
                var marker = "\"description\":";
                var i = text.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
                if (i < 0) return "";
                var start = text.IndexOf('"', i + marker.Length) + 1;
                var end = text.IndexOf('"', start);
                if (start < 1 || end < 0 || end < start) return "";
                return text.Substring(start, end - start);
            }
            catch { return ""; }
        }

        private void WriteDescription(string mainFilePath, string description)
        {
            var json = mainFilePath + ".json";
            var safe = (description ?? "").Replace("\\", "\\\\").Replace("\"", "\\\"");
            var payload = "{ \"description\": \"" + safe + "\" }";
            System.IO.File.WriteAllText(json, payload);
        }
    }
}