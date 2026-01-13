using Autodesk.Revit.DB;
using DevExpress.Mvvm;
using RoomWizard.Data;
using RoomWizard.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace RoomWizard.ViewModels
{
    public class RoomMainViewModel : ViewModelBase
    {
        private IRoomDataProvider _roomDataProvider;
        public RoomMainViewModel(IRoomDataProvider roomDataProvider)
        {
            this._roomDataProvider = roomDataProvider;
            ShowCommand = new DelegateCommand<RoomViewModel>(Show);
        }

        public ObservableCollection<RoomViewModel> Rooms { get; } = new();

        public ObservableCollection<Material> Materials { get; } = new();


        public DelegateCommand<RoomViewModel> ShowCommand { get; }
        public void Load()
        {

            var models = _roomDataProvider.GetRooms();

            Rooms.Clear();
            foreach (var m in models)
            {
                Rooms.Add(new RoomViewModel(m, _roomDataProvider));

            }
            Materials.Clear();

            foreach (var m in _roomDataProvider.GetMaterials())
                Materials.Add(m);


        }

        public void Show(RoomViewModel room)
        {
            if (room == null) return;

            
            _roomDataProvider.ShowBoundingBox(room.Number);
        }


    }
}
