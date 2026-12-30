using ClosedXML.Excel;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Features.Reports.Payroll;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace SmaratHR.HRManagementSystem.Infrastructure.Services
{
   

    public class ExcelService : IExcelService
    {
        private const string HeaderBackgroundColorHex = "#1F4E78";
        private const string AlternateRowColorHex = "#F2F6FA";
        private const string MoneyFormat = "#,##0.00";
        private const int HeaderRowIndex = 4;
        private const int FirstDataColumnIndex = 1;
        private const int TotalColumns = 16;

        public byte[] GeneratePayrollReport(List<PayrollReportDto> payrolls, string sheetName)
        {
            if (payrolls == null)
            {
                payrolls = new List<PayrollReportDto>();
            }

            if (string.IsNullOrWhiteSpace(sheetName))
            {
                sheetName = "Payroll Report";
            }

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add(SanitizeSheetName(sheetName));

                WriteTitle(worksheet);
                WriteGeneratedDate(worksheet);
                WriteHeaders(worksheet);
                int lastDataRow = WriteDataRows(worksheet, payrolls);
                WriteSummary(worksheet, payrolls, lastDataRow);

                ApplyBorders(worksheet, lastDataRow);
                AutoFitColumns(worksheet);
                FreezeHeaderRow(worksheet);
                EnableAutoFilter(worksheet, lastDataRow);

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return stream.ToArray();
                }
            }
        }

        private string SanitizeSheetName(string sheetName)
        {
            var invalidChars = new char[] { '\\', '/', '?', '*', '[', ']', ':' };
            var sanitized = sheetName;

            foreach (var invalidChar in invalidChars)
            {
                sanitized = sanitized.Replace(invalidChar, ' ');
            }

            if (sanitized.Length > 31)
            {
                sanitized = sanitized.Substring(0, 31);
            }

            return sanitized;
        }

        private void WriteTitle(IXLWorksheet worksheet)
        {
            worksheet.Cell(1, 1).Value = "SMARAT HR";
            var titleRange = worksheet.Range(1, 1, 1, TotalColumns);
            titleRange.Merge();
            titleRange.Style.Font.SetBold(true);
            titleRange.Style.Font.SetFontSize(16);
            titleRange.Style.Font.FontColor = XLColor.FromHtml(HeaderBackgroundColorHex);
            titleRange.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            worksheet.Cell(2, 1).Value = "Payroll Report";
            var subtitleRange = worksheet.Range(2, 1, 2, TotalColumns);
            subtitleRange.Merge();
            subtitleRange.Style.Font.SetBold(true);
            subtitleRange.Style.Font.SetFontSize(12);
            subtitleRange.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
        }

        private void WriteGeneratedDate(IXLWorksheet worksheet)
        {
            worksheet.Cell(3, 1).Value = "Generated Date: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
            var dateRange = worksheet.Range(3, 1, 3, TotalColumns);
            dateRange.Merge();
            dateRange.Style.Font.SetItalic(true);
            dateRange.Style.Font.SetFontSize(9);
            dateRange.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
        }

        private void WriteHeaders(IXLWorksheet worksheet)
        {
            string[] headers = new string[]
            {
                "Employee Code",
                "Employee Name",
                "Department",
                "Position",
                "Basic Salary",
                "Housing Allowance",
                "Transportation Allowance",
                "Other Allowance",
                "Overtime",
                "Late Deduction",
                "Leave Deduction",
                "Insurance",
                "Tax",
                "Gross Salary",
                "Net Salary",
                "Status"
            };

            for (int i = 0; i < headers.Length; i++)
            {
                var cell = worksheet.Cell(HeaderRowIndex, FirstDataColumnIndex + i);
                cell.Value = headers[i];
                cell.Style.Font.SetBold(true);
                cell.Style.Font.FontColor = XLColor.White;
                cell.Style.Fill.BackgroundColor = XLColor.FromHtml(HeaderBackgroundColorHex);
                cell.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                cell.Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center);
            }

            worksheet.Row(HeaderRowIndex).Height = 20;
        }

        private int WriteDataRows(IXLWorksheet worksheet, List<PayrollReportDto> payrolls)
        {
            int currentRow = HeaderRowIndex + 1;

            for (int i = 0; i < payrolls.Count; i++)
            {
                var payroll = payrolls[i];
                bool isAlternate = i % 2 != 0;

                worksheet.Cell(currentRow, 1).Value = payroll.EmployeeCode ?? string.Empty;
                worksheet.Cell(currentRow, 2).Value = payroll.EmployeeName ?? string.Empty;
                worksheet.Cell(currentRow, 3).Value = payroll.Department ?? string.Empty;
                worksheet.Cell(currentRow, 4).Value = payroll.Position ?? string.Empty;
                worksheet.Cell(currentRow, 5).Value = payroll.BasicSalary;
                worksheet.Cell(currentRow, 6).Value = payroll.HousingAllowance;
                worksheet.Cell(currentRow, 7).Value = payroll.TransportationAllowance;
                worksheet.Cell(currentRow, 8).Value = payroll.OtherAllowance;
                worksheet.Cell(currentRow, 9).Value = payroll.OvertimeAmount;
                worksheet.Cell(currentRow, 10).Value = payroll.LateDeduction;
                worksheet.Cell(currentRow, 11).Value = payroll.LeaveDeduction;
                worksheet.Cell(currentRow, 12).Value = payroll.InsuranceDeduction;
                worksheet.Cell(currentRow, 13).Value = payroll.TaxDeduction;
                worksheet.Cell(currentRow, 14).Value = payroll.GrossSalary;
                worksheet.Cell(currentRow, 15).Value = payroll.NetSalary;
                worksheet.Cell(currentRow, 16).Value = payroll.Status ?? string.Empty;

                for (int col = 5; col <= 15; col++)
                {
                    worksheet.Cell(currentRow, col).Style.NumberFormat.Format = MoneyFormat;
                }

                var rowRange = worksheet.Range(currentRow, 1, currentRow, TotalColumns);

                if (isAlternate)
                {
                    rowRange.Style.Fill.BackgroundColor = XLColor.FromHtml(AlternateRowColorHex);
                }

                currentRow++;
            }

            return currentRow - 1;
        }

        private void WriteSummary(IXLWorksheet worksheet, List<PayrollReportDto> payrolls, int lastDataRow)
        {
            int totalEmployees = payrolls.Count;
            decimal totalGross = payrolls.Sum(p => p.GrossSalary);
            decimal totalInsurance = payrolls.Sum(p => p.InsuranceDeduction);
            decimal totalTax = payrolls.Sum(p => p.TaxDeduction);
            decimal totalNet = payrolls.Sum(p => p.NetSalary);

            int summaryStartRow = lastDataRow + 2;

            var summaryTitleCell = worksheet.Cell(summaryStartRow, 1);
            summaryTitleCell.Value = "Summary";
            summaryTitleCell.Style.Font.SetBold(true);
            summaryTitleCell.Style.Font.SetFontSize(12);
            summaryTitleCell.Style.Font.FontColor = XLColor.FromHtml(HeaderBackgroundColorHex);

            int row = summaryStartRow + 1;

            worksheet.Cell(row, 1).Value = "Total Employees";
            worksheet.Cell(row, 1).Style.Font.SetBold(true);
            worksheet.Cell(row, 2).Value = totalEmployees;
            worksheet.Cell(row, 2).Style.Font.SetBold(true);
            row++;

            worksheet.Cell(row, 1).Value = "Total Gross Salary";
            worksheet.Cell(row, 1).Style.Font.SetBold(true);
            worksheet.Cell(row, 2).Value = totalGross;
            worksheet.Cell(row, 2).Style.Font.SetBold(true);
            worksheet.Cell(row, 2).Style.NumberFormat.Format = MoneyFormat;
            row++;

            worksheet.Cell(row, 1).Value = "Total Insurance";
            worksheet.Cell(row, 1).Style.Font.SetBold(true);
            worksheet.Cell(row, 2).Value = totalInsurance;
            worksheet.Cell(row, 2).Style.Font.SetBold(true);
            worksheet.Cell(row, 2).Style.NumberFormat.Format = MoneyFormat;
            row++;

            worksheet.Cell(row, 1).Value = "Total Tax";
            worksheet.Cell(row, 1).Style.Font.SetBold(true);
            worksheet.Cell(row, 2).Value = totalTax;
            worksheet.Cell(row, 2).Style.Font.SetBold(true);
            worksheet.Cell(row, 2).Style.NumberFormat.Format = MoneyFormat;
            row++;

            worksheet.Cell(row, 1).Value = "Total Net Salary";
            worksheet.Cell(row, 1).Style.Font.SetBold(true);
            worksheet.Cell(row, 2).Value = totalNet;
            worksheet.Cell(row, 2).Style.Font.SetBold(true);
            worksheet.Cell(row, 2).Style.NumberFormat.Format = MoneyFormat;
        }

        private void ApplyBorders(IXLWorksheet worksheet, int lastDataRow)
        {
            var tableRange = worksheet.Range(HeaderRowIndex, 1, lastDataRow, TotalColumns);
            tableRange.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
            tableRange.Style.Border.SetInsideBorder(XLBorderStyleValues.Thin);
            tableRange.Style.Border.SetOutsideBorderColor(XLColor.Black);
            tableRange.Style.Border.SetInsideBorderColor(XLColor.Black);
        }

        private void AutoFitColumns(IXLWorksheet worksheet)
        {
            worksheet.Columns(1, TotalColumns).AdjustToContents();
        }

        private void FreezeHeaderRow(IXLWorksheet worksheet)
        {
            worksheet.SheetView.FreezeRows(HeaderRowIndex);
        }

        private void EnableAutoFilter(IXLWorksheet worksheet, int lastDataRow)
        {
            var filterRange = worksheet.Range(HeaderRowIndex, 1, lastDataRow, TotalColumns);
            filterRange.SetAutoFilter();
        }
    }
}