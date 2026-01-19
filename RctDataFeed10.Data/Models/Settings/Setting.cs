// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

namespace RctDataFeed10.Data.Models.Settings;

public class Setting
{
    public string DefaultConnection { get; set; }
    public string Url { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public string AllowedHosts { get; set; }

    public Setting()
    {
        DefaultConnection = "Server=MSI-KATANA;Database=eRctWebDB;User=msi;Password=password;TrustServerCertificate=True;MultipleActiveResultSets=true";
        Url = "https://localhost:63861/";
        Email = "rctfeed10@rectron.co.za";
        Password = "R80qol1z!!##";
        AllowedHosts = "*";
    }
}
