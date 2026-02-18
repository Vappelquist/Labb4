using Microsoft.EntityFrameworkCore;
using Labb4.Scaffold;
using System;
using System.Collections.Generic;
using System.Text;


namespace Labb4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Menu menu = new Menu();
            menu.ShowMainMenu();

        }
    }
}
//Scaffold - DbContext "Server=localhost;Database=School;Trust_Connection=True;TrustServerCertificate=True;" Microsoft.EntityFrameworkCore.SqlServer - OutputDir Scaffold - Force
//Scaffold - DbContext "Server=localhost;Database=School;Trust_Connection=True;TrustServerCertificate=True;" Microsoft.EntityFrameworkCore.SqlServer - OutputDir Scaffold - Force
//PM> Scaffold-DbContext "Server=localhost;Database=School;integrated security=true;TrustServerCertificate=True;" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Scaffold -Force
