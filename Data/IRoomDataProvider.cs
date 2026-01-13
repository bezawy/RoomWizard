using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using Autodesk.Revit.UI;
using DevExpress.Mvvm.Native;
using RoomWizard.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RoomWizard.Data
{
    public interface IRoomDataProvider
    {

        List<RoomModel> GetRooms();
        List<Material> GetMaterials();

        void ShowBoundingBox(string roomNumber);

        public class RoomDataProvider : IRoomDataProvider
        {

            #region Fields
            private readonly UIDocument _uidoc;
            private readonly Document _doc;
            #endregion

            #region ctor

            public RoomDataProvider(UIDocument uidoc)
            {
                _uidoc = uidoc;
                _doc = uidoc.Document;

            }


            #endregion


            public List<RoomModel> GetRooms()
            {
                // Collect all rooms in the document
                var rooms =
                new FilteredElementCollector(_doc).OfClass(typeof(SpatialElement)).ToElements()
                .OfType<Room>().Where(r => r.Area != 0)
                .ToList();



                var models = new List<RoomModel>();
                /// Populate the Rooms collection in the view model
                foreach (var r in rooms)
                {
                    RoomModel rm = new RoomModel
                    {
                        Name = r.Name,
                        Number = r.Number,
                        Area = Math.Round(r.Area, 2),
                        Volume = Math.Round(r.Volume, 2),
                        FloorThickness = 0,
                        FloorMaterial = string.Empty
                    };


                    models.Add(rm);
                }

                return models;
            }
            public List<Material> GetMaterials()
            {
                return new FilteredElementCollector(_doc)
                    .OfClass(typeof(Material))
                    .Cast<Material>()
                    .OrderBy(m => m.Name)
                    .ToList();
            }


            public void ShowBoundingBox(string roomNumber)
            {
                try
                {


                    Room targetRoom = new FilteredElementCollector(_doc).OfClass(typeof(SpatialElement)).OfType<Room>()
                   .FirstOrDefault(r => r.Number == roomNumber);
                    /// Set Section Box
                    View3D view3D = new FilteredElementCollector(_doc)
                        .OfClass(typeof(View3D)).ToElements().Cast<View3D>().Where(v => !v.IsTemplate).FirstOrDefault();

                    View3D roomview;
                    using Transaction trans = new Transaction(_doc, "Duplicate 3d view");
                    {
                        trans.Start();
                        roomview = _doc.GetElement(view3D.Duplicate(ViewDuplicateOption.Duplicate)) as View3D;
                        trans.Commit();

                    }


                    _uidoc.ActiveView = roomview;

                    using Transaction trans2 = new Transaction(_doc, "Duplicate 3d view");
                    {
                        trans2.Start();
                        var rooms = new FilteredElementCollector(_doc).OfClass(typeof(SpatialElement)).ToElements().OfType<Room>().Where(r => r.Area != 0).ToList();



                        BoundingBoxXYZ bbox = targetRoom.get_BoundingBox(roomview);
                        double offset = 1.0; // 1 foot offset
                        bbox.Min = new XYZ(bbox.Min.X - offset, bbox.Min.Y - offset, bbox.Min.Z - offset);
                        bbox.Max = new XYZ(bbox.Max.X + offset, bbox.Max.Y + offset, bbox.Max.Z + offset);
                        roomview.SetSectionBox(bbox);

                        ////
                        /// Get Boundary Rooms 
                        SpatialElementBoundaryOptions spatialElementBoundaryOptions = new SpatialElementBoundaryOptions();
                        spatialElementBoundaryOptions.SpatialElementBoundaryLocation = SpatialElementBoundaryLocation.Finish;
                        spatialElementBoundaryOptions.StoreFreeBoundaryFaces = true;
                        var boundarySegments = targetRoom.GetBoundarySegments(spatialElementBoundaryOptions)
                            .Select(loop => loop.Select(seg => seg.GetCurve()).ToList()).ToList(); // Converts segments to curves



                        trans2.Commit();

                    }
                }

                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }


        }



    }
}
