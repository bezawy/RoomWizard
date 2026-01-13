using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using RoomWizard;
using System;
using System.Windows.Forms;

namespace RoomWizard.Commands
{
    [Transaction(TransactionMode.Manual)]

    public class Command : IExternalCommand
    {

        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {

            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;

            try
            {
                Application.Run(new MainForm(uidoc));
                
                return Result.Succeeded;
            }




            catch (Exception ex)
            {
                message = ex.Message;
                return Result.Failed;
            }
        }
    }
}