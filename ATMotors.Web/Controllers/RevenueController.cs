using ATMotors.Web.Services;
using Microsoft.AspNetCore.Mvc;
using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;


using QDocument = QuestPDF.Fluent.Document;

namespace ATMotors.Web.Controllers
{
    public class RevenueController : Controller
    {
        private readonly RevenueApiClient _revenueApi;

        public RevenueController(RevenueApiClient revenueApi)
        {
            _revenueApi = revenueApi;
        }

        private bool IsAdmin() => HttpContext.Session.GetString("Role") == "Admin";

        public async Task<IActionResult> Index(DateTime? start, DateTime? end)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            decimal total = 0m;
            List<(string Date, decimal Total)> daily = new();

            if (start != null && end != null)
            {
                (total, daily) = await _revenueApi.GetRevenueRangeAsync(start.Value, end.Value);
                ViewBag.Start = start.Value.ToString("yyyy-MM-dd");
                ViewBag.End = end.Value.ToString("yyyy-MM-dd");
            }
            else
            {
                ViewBag.Start = "";
                ViewBag.End = "";
            }

            ViewBag.Total = total;
            ViewBag.Dates = daily.Select(d => d.Date).ToList();
            ViewBag.Values = daily.Select(d => d.Total).ToList();
            ViewBag.Daily = daily;

            return View();
        }

        //  Xuất Excel
        public async Task<IActionResult> ExportExcel(DateTime start, DateTime end)
        {
            var (total, daily) = await _revenueApi.GetRevenueRangeAsync(start, end);

            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("Revenue");

            ws.Cell(1, 1).Value = "Ngày";
            ws.Cell(1, 2).Value = "Doanh thu";

            int row = 2;
            foreach (var d in daily)
            {
                ws.Cell(row, 1).Value = d.Date;
                ws.Cell(row, 2).Value = d.Total;
                row++;
            }
            ws.Cell(row, 1).Value = "Tổng";
            ws.Cell(row, 2).Value = total;

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Position = 0;
            return File(stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"Revenue_{start:yyyyMMdd}_{end:yyyyMMdd}.xlsx");
        }

        //  Xuất PDF
        public async Task<IActionResult> ExportPdf(DateTime start, DateTime end)
        {
            var (total, daily) = await _revenueApi.GetRevenueRangeAsync(start, end);

            var doc = QDocument.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(20);
                    page.Header().Text($"Báo cáo doanh thu {start:dd/MM/yyyy} - {end:dd/MM/yyyy}")
                        .FontSize(16).Bold();
                    page.Content().Table(table =>
                    {
                        table.ColumnsDefinition(c =>
                        {
                            c.RelativeColumn();
                            c.RelativeColumn();
                        });

                        table.Header(h =>
                        {
                            h.Cell().Text("Ngày").Bold();
                            h.Cell().Text("Doanh thu").Bold();
                        });

                        foreach (var d in daily)
                        {
                            table.Cell().Text(d.Date);
                            table.Cell().Text($"{d.Total:N0} VND");
                        }

                        table.Cell().Text("Tổng").Bold();
                        table.Cell().Text($"{total:N0} VND").Bold();
                    });
                });
            });

            var pdf = doc.GeneratePdf();
            return File(pdf, "application/pdf", $"Revenue_{start:yyyyMMdd}_{end:yyyyMMdd}.pdf");
        }
    }
}
