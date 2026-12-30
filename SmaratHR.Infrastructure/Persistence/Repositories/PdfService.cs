
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Features.Reports.Payroll;
using System.Globalization;
using System.Linq;

namespace SmaratHR.HRManagementSystem.Infrastructure.Services
{

    

    public class PdfService : IPdfService
    {
        private static readonly string HeaderBackgroundColor = "#1F4E78";
        private static readonly string HeaderTextColor = "#FFFFFF";
        private static readonly string BorderColor = "#B0B0B0";
        private static readonly string AlternateRowColor = "#F2F6FA";
        private static readonly string WhiteColor = "#FFFFFF";
        private static readonly CultureInfo ReportCulture = CultureInfo.InvariantCulture;

        public PdfService()
        {
            QuestPDF.Settings.License = LicenseType.Community;
        }

        public byte[] GeneratePayrollReport(List<PayrollReportDto> payrolls, string title)
        {
            if (payrolls == null)
            {
                payrolls = new List<PayrollReportDto>();
            }

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(9).FontFamily("Arial"));

                    page.Header().Element(headerContainer => ComposeHeader(headerContainer, title));

                    page.Content().Element(contentContainer => ComposeContent(contentContainer, payrolls));

                    page.Footer().Element(ComposeFooter);
                });
            });

            return document.GeneratePdf();
        }

        private void ComposeHeader(IContainer container, string title)
        {
            container.Column(column =>
            {
                column.Item().AlignCenter().Text("SMARAT HR")
                    .FontSize(18)
                    .Bold()
                    .FontColor(HeaderBackgroundColor);

                column.Item().AlignCenter().Text(string.IsNullOrWhiteSpace(title) ? "Payroll Report" : title)
                    .FontSize(13)
                    .SemiBold()
                    .FontColor("#333333");

                column.Item().PaddingTop(4).LineHorizontal(1).LineColor(BorderColor);

                column.Item().PaddingTop(6).Row(row =>
                {
                    row.RelativeItem().Text(text =>
                    {
                        text.Span("Generated Date: ").SemiBold().FontSize(8);
                        text.Span(DateTime.Now.ToString("dd/MM/yyyy HH:mm", ReportCulture)).FontSize(8);
                    });
                });

                column.Item().PaddingTop(4).LineHorizontal(1).LineColor(BorderColor);
            });
        }

        private void ComposeContent(IContainer container, List<PayrollReportDto> payrolls)
        {
            container.PaddingTop(10).Column(column =>
            {
                column.Item().Element(tableContainer => ComposeTable(tableContainer, payrolls));

                column.Item().PaddingTop(15).Element(summaryContainer => ComposeSummary(summaryContainer, payrolls));
            });
        }

        private void ComposeTable(IContainer container, List<PayrollReportDto> payrolls)
        {
            container.Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.ConstantColumn(45);
                    columns.RelativeColumn(2.2f);
                    columns.RelativeColumn(1.6f);
                    columns.RelativeColumn(1.6f);
                    columns.RelativeColumn(1.4f);
                    columns.RelativeColumn(1.4f);
                    columns.RelativeColumn(1.4f);
                    columns.RelativeColumn(1.4f);
                    columns.RelativeColumn(1.4f);
                    columns.RelativeColumn(1.4f);
                    columns.RelativeColumn(1.4f);
                    columns.RelativeColumn(1.4f);
                    columns.RelativeColumn(1.4f);
                    columns.RelativeColumn(1.6f);
                    columns.RelativeColumn(1.6f);
                    columns.ConstantColumn(50);
                });

                table.Header(header =>
                {
                    header.Cell().Element(HeaderCellStyle).Text("Code");
                    header.Cell().Element(HeaderCellStyle).Text("Employee Name");
                    header.Cell().Element(HeaderCellStyle).Text("Department");
                    header.Cell().Element(HeaderCellStyle).Text("Position");
                    header.Cell().Element(HeaderCellStyle).Text("Basic");
                    header.Cell().Element(HeaderCellStyle).Text("Housing");
                    header.Cell().Element(HeaderCellStyle).Text("Transport");
                    header.Cell().Element(HeaderCellStyle).Text("Other");
                    header.Cell().Element(HeaderCellStyle).Text("Overtime");
                    header.Cell().Element(HeaderCellStyle).Text("Late Ded.");
                    header.Cell().Element(HeaderCellStyle).Text("Leave Ded.");
                    header.Cell().Element(HeaderCellStyle).Text("Insurance");
                    header.Cell().Element(HeaderCellStyle).Text("Tax");
                    header.Cell().Element(HeaderCellStyle).Text("Gross");
                    header.Cell().Element(HeaderCellStyle).Text("Net");
                    header.Cell().Element(HeaderCellStyle).Text("Status");
                });

                for (int i = 0; i < payrolls.Count; i++)
                {
                    var payroll = payrolls[i];
                    bool isAlternate = i % 2 != 0;

                    table.Cell().Element(x => BodyCellStyle(x, isAlternate)).Text(payroll.EmployeeCode ?? string.Empty);
                    table.Cell().Element(x => BodyCellStyle(x, isAlternate)).Text(payroll.EmployeeName ?? string.Empty);
                    table.Cell().Element(x => BodyCellStyle(x, isAlternate)).Text(payroll.Department ?? string.Empty);
                    table.Cell().Element(x => BodyCellStyle(x, isAlternate)).Text(payroll.Position ?? string.Empty);
                    table.Cell().Element(x => BodyCellStyle(x, isAlternate)).AlignRight().Text(FormatCurrency(payroll.BasicSalary));
                    table.Cell().Element(x => BodyCellStyle(x, isAlternate)).AlignRight().Text(FormatCurrency(payroll.HousingAllowance));
                    table.Cell().Element(x => BodyCellStyle(x, isAlternate)).AlignRight().Text(FormatCurrency(payroll.TransportationAllowance));
                    table.Cell().Element(x => BodyCellStyle(x, isAlternate)).AlignRight().Text(FormatCurrency(payroll.OtherAllowance));
                    table.Cell().Element(x => BodyCellStyle(x, isAlternate)).AlignRight().Text(FormatCurrency(payroll.OvertimeAmount));
                    table.Cell().Element(x => BodyCellStyle(x, isAlternate)).AlignRight().Text(FormatCurrency(payroll.LateDeduction));
                    table.Cell().Element(x => BodyCellStyle(x, isAlternate)).AlignRight().Text(FormatCurrency(payroll.LeaveDeduction));
                    table.Cell().Element(x => BodyCellStyle(x, isAlternate)).AlignRight().Text(FormatCurrency(payroll.InsuranceDeduction));
                    table.Cell().Element(x => BodyCellStyle(x, isAlternate)).AlignRight().Text(FormatCurrency(payroll.TaxDeduction));
                    table.Cell().Element(x => BodyCellStyle(x, isAlternate)).AlignRight().Text(FormatCurrency(payroll.GrossSalary));
                    table.Cell().Element(x => BodyCellStyle(x, isAlternate)).AlignRight().Text(FormatCurrency(payroll.NetSalary));
                    table.Cell().Element(x => BodyCellStyle(x, isAlternate)).Text(payroll.Status ?? string.Empty);
                }
            });
        }

        private IContainer HeaderCellStyle(IContainer container)
        {
            return container
                .Background(HeaderBackgroundColor)
                .Border(1)
                .BorderColor(BorderColor)
                .Padding(4)
                .DefaultTextStyle(x => x.FontColor(HeaderTextColor).Bold().FontSize(7.5f));
        }

        private IContainer BodyCellStyle(IContainer container, bool isAlternate)
        {
            var styledContainer = container
                .Background(isAlternate ? AlternateRowColor : WhiteColor)
                .Border(1)
                .BorderColor(BorderColor)
                .Padding(4);

            return styledContainer.DefaultTextStyle(x => x.FontSize(7.5f).FontColor("#222222"));
        }

        private void ComposeSummary(IContainer container, List<PayrollReportDto> payrolls)
        {
            int totalEmployees = payrolls.Count;
            decimal totalGross = payrolls.Sum(p => p.GrossSalary);
            decimal totalInsurance = payrolls.Sum(p => p.InsuranceDeduction);
            decimal totalTax = payrolls.Sum(p => p.TaxDeduction);
            decimal totalNet = payrolls.Sum(p => p.NetSalary);

            container.Border(1).BorderColor(BorderColor).Padding(10).Column(column =>
            {
                column.Item().Text("Summary").Bold().FontSize(11).FontColor(HeaderBackgroundColor);

                column.Item().PaddingTop(6).Row(row =>
                {
                    row.RelativeItem().Text(text =>
                    {
                        text.Span("Total Employees: ").SemiBold();
                        text.Span(totalEmployees.ToString(ReportCulture));
                    });

                    row.RelativeItem().Text(text =>
                    {
                        text.Span("Total Gross Salary: ").SemiBold();
                        text.Span(FormatCurrency(totalGross));
                    });
                });

                column.Item().PaddingTop(4).Row(row =>
                {
                    row.RelativeItem().Text(text =>
                    {
                        text.Span("Total Insurance: ").SemiBold();
                        text.Span(FormatCurrency(totalInsurance));
                    });

                    row.RelativeItem().Text(text =>
                    {
                        text.Span("Total Tax: ").SemiBold();
                        text.Span(FormatCurrency(totalTax));
                    });
                });

                column.Item().PaddingTop(4).Row(row =>
                {
                    row.RelativeItem().Text(text =>
                    {
                        text.Span("Total Net Salary: ").SemiBold();
                        text.Span(FormatCurrency(totalNet));
                    });
                });
            });
        }

        private void ComposeFooter(IContainer container)
        {
            container.Column(column =>
            {
                column.Item().LineHorizontal(1).LineColor(BorderColor);

                column.Item().PaddingTop(4).Row(row =>
                {
                    row.RelativeItem().Text("Generated by Smarat HR System")
                        .FontSize(8)
                        .FontColor("#666666");

                    row.RelativeItem().AlignRight().Text(text =>
                    {
                        text.CurrentPageNumber().FontSize(8).FontColor("#666666");
                        text.Span(" / ").FontSize(8).FontColor("#666666");
                        text.TotalPages().FontSize(8).FontColor("#666666");
                    });
                });
            });
        }

        private string FormatCurrency(decimal value)
        {
            return value.ToString("N2", ReportCulture);
        }
    }
}