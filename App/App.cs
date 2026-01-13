using Autodesk.Revit.UI;
using ricaun.Revit.UI;
using RoomWizard.Commands;
using System;
using System.Windows.Media.Imaging;
namespace RoomWizard.App
{

    [AppLoader]
    public class App : IExternalApplication
    {
        private static RibbonPanel panelA;
      
        

        public Result OnStartup(UIControlledApplication application)
        {


            try
            {
                // Create Tab
                application.CreateRibbonTab("DXHome");

                #region Panel A

                // Panel A
                panelA = application.CreateRibbonPanel("DXHome", "DXV Data Drid");

                // Button One
                var btnOne = panelA.CreatePushButton<Command>("One")
                    .SetText("Rooms Info")
                    .SetToolTip("Button Two Tool Tip").SetLongDescription("This Command is great, It's really great.")
                    .SetImage(new BitmapImage(new Uri("pack://application:,,,/RoomWizard;component/Resources/grid-16bit - Copy.ico"))) //16bit
                    .SetLargeImage(new BitmapImage(new Uri("pack://application:,,,/RoomWizard;component/Resources/grid-48bit.ico"))) //32bit
                    .SetToolTipImage(new BitmapImage(new Uri("pack://application:,,,/RoomWizard;component/Resources/grid-48bit.ico"))); //48bit


                //panelA.RowStackedItems(btnOne);

                #endregion

            }

            catch (Exception ex)
            {
                Autodesk.Revit.UI.TaskDialog.Show("Error", ex.Message);
                return Result.Failed;
            }

            return Result.Succeeded;
        }

        public Result OnShutdown(UIControlledApplication application)
        {
           
            panelA.Remove();
           
            return Result.Succeeded;
        }

     
    }
}
