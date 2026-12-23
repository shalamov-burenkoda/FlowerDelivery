using System.Windows;
using FlowerDelivery.Data;
using Microsoft.EntityFrameworkCore;

namespace FlowerDelivery
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            using (var context = new AppDbContext())
            {
                context.Database.Migrate();
            }
        }
    }
}