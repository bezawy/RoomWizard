using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using DevExpress.XtraRichEdit.Unicode;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace RoomWizard.Models
{
    public  class RoomModel

    {
        

        [BindableProperty]
        public virtual string Number { get; set; }
        [BindableProperty]
        public virtual string Name { get; set; }
        [BindableProperty]
        public virtual double Area { get; set; }
        [BindableProperty]
        public virtual double Volume { get; set; }

        /// Selected material (per row)
        [BindableProperty]
        public virtual string FloorMaterial { get; set; }

        [BindableProperty]
        public virtual double FloorThickness { get; set; }


    }
}
