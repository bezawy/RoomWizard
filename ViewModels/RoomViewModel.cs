using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using DevExpress.Mvvm;
using RoomWizard.Data;
using RoomWizard.Models;
using System.Collections.ObjectModel;

namespace RoomWizard.ViewModels
{
    public class RoomViewModel : ViewModelBase
    {

        private IRoomDataProvider _roomDataProvider;

        private RoomModel _model;
       
        public RoomViewModel(RoomModel roomModel, IRoomDataProvider roomDataProvider)
        {
            _roomDataProvider = roomDataProvider;
            _model = roomModel;
        }


        public string Number
        {
            get => _model.Number;
            set
            {
                _model.Number = value;
                RaisePropertyChanged(nameof(Number));
            }
        }

        public string Name
        {
            get => _model.Name;
            set
            {
                _model.Name = value;
                RaisePropertyChanged(nameof(Name));
            }
        }

        public double Area
        {
            get => _model.Area;
            set
            {
                _model.Area = value;
                RaisePropertyChanged(nameof(Area));
            }
        }

        public double Volume
        {
            get => _model.Volume;
            set
            {
                _model.Volume = value;
                RaisePropertyChanged(nameof(Volume));
            }
        }

        public string SelectedMaterial
        {
            get => _model.FloorMaterial;
            set
            {
                _model.FloorMaterial = value;
                RaisePropertyChanged(nameof(SelectedMaterial));
            }
        }
        public double FloorThickness
        {
            get => _model.FloorThickness;
            set
            {
                _model.FloorThickness = value;
                RaisePropertyChanged(nameof(FloorThickness));
            }
        }


       

    }
}
