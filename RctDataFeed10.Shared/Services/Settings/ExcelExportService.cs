// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using ClosedXML.Excel;

using RctDataFeed10.Data.Services.Views;

namespace RctDataFeed10.Data.Services.Settings;

public class ExcelExportService
{
    private readonly IRegisteredUserViewService registeredUserViewService;

    public ExcelExportService(IRegisteredUserViewService registeredUserViewService)
    {
        this.registeredUserViewService = registeredUserViewService;
    }

    public async Task<MemoryStream> GenerateRegisteredUsersExcelAsync()
    {
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("RegisteredUsers");

        // Get all registered users view
        var registeredUsers = await registeredUserViewService.GetAllRegisteredUsersViewAsync();

        // Define columns (using the RegisteredUserView properties)
        var columns = new[]
        {
                        "ID", "AccountNumber", "RegisteredName", "Branch", "Level",
                        "Contact", "Email", "Mobile", "Status", "CreatedBy",
                        "ModifiedBy", "DateCreated", "DateModified", "IsJHB",
                        "IsCPT", "IsDBN", "IsPLZ", "IsBLM"
                    };

        // Add header row
        for (int i = 0; i < columns.Length; i++)
        {
            worksheet.Cell(1, i + 1).Value = columns[i];
            worksheet.Cell(1, i + 1).Style.Font.Bold = true;
        }

        // Add data rows
        int row = 2;
        foreach (var user in registeredUsers)
        {
            worksheet.Cell(row, 1).Value = user.ID.ToString();
            worksheet.Cell(row, 2).Value = user.AccountNumber;
            worksheet.Cell(row, 3).Value = user.RegisteredName;
            worksheet.Cell(row, 4).Value = user.Branch;
            worksheet.Cell(row, 5).Value = user.Level;
            worksheet.Cell(row, 6).Value = user.Contact;
            worksheet.Cell(row, 7).Value = user.Email;
            worksheet.Cell(row, 8).Value = user.Mobile;
            worksheet.Cell(row, 9).Value = user.Status;
            worksheet.Cell(row, 10).Value = user.CreatedBy;
            worksheet.Cell(row, 11).Value = user.ModifiedBy;
            worksheet.Cell(row, 12).Value = user.DateCreated;
            worksheet.Cell(row, 13).Value = user.DateModified;
            worksheet.Cell(row, 14).Value = user.IsJHB.ToString();
            worksheet.Cell(row, 15).Value = user.IsCPT.ToString();
            worksheet.Cell(row, 16).Value = user.IsDBN.ToString();
            worksheet.Cell(row, 17).Value = user.IsPLZ.ToString();
            worksheet.Cell(row, 18).Value = user.IsBLM.ToString();

            row++;
        }

        // Auto-fit columns
        worksheet.Columns().AdjustToContents();

        // Save to memory stream
        var memoryStream = new MemoryStream();
        workbook.SaveAs(memoryStream);
        memoryStream.Position = 0;

        return memoryStream;
    }
}
