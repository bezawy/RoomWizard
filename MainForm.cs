using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using DevExpress.Mvvm;
using DevExpress.Mvvm.POCO;
using DevExpress.Utils.MVVM;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using RoomWizard.Data;
using RoomWizard.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static RoomWizard.Data.IRoomDataProvider;
namespace RoomWizard
{
    public partial class MainForm : DevExpress.XtraEditors.XtraForm
    {
        private UIDocument _uidoc;
        private RoomMainViewModel _viewModel;
        public MainForm(UIDocument uidoc)
        {
            InitializeComponent();
            _uidoc = uidoc;
            var dataProvider = new RoomDataProvider(_uidoc);
            _viewModel = new RoomMainViewModel(dataProvider);

            InitializeGridCustomization();

            if (!mvvmContext.IsDesignMode)
                InitializeMVVMBindings();
        }

        private void InitializeMVVMBindings()
        {

            //mvvmContext.ViewModelType = typeof(RoomMainViewModel);
            mvvmContext.SetViewModel(typeof(RoomMainViewModel), _viewModel);

            var fluent = mvvmContext.OfType<RoomMainViewModel>();

            /// Binding DataGrid Section
            #region  DataGrid Section

            fluent.ViewModel.Load();

            fluent.SetBinding(gridControl, gc => gc.DataSource, x => x.Rooms);
            #endregion
        }

        #region --- GRID CUSTOMIZATION METHOD ---
        private void InitializeGridCustomization()
        {
            var view = gridControl.MainView as DevExpress.XtraGrid.Views.Grid.GridView;

            /// A. Prevent columns defined in the designer or runtime from being duplicated
            view.OptionsBehavior.AutoPopulateColumns = false;
            view.Columns.Clear(); /// Clears any existing columns for a clean manual setup

            ///  COLUMN 1: PREVIEW BUTTON
            GridColumn colPreview = view.Columns.AddField("Preview"); /// Column ID
            colPreview.Visible = true;
            colPreview.Caption = "Preview";
            colPreview.Width = 60;

            /// Create the Button Editor
            RepositoryItemButtonEdit btnPreview = new RepositoryItemButtonEdit();
            btnPreview.TextEditStyle = TextEditStyles.HideTextEditor; /// Shows only the button, hides the text area
            btnPreview.Buttons[0].Kind = ButtonPredefines.Glyph;
            btnPreview.Buttons[0].Caption = "Preview";



            /// Handle the Button Click Event
            btnPreview.ButtonClick += (s, e) =>
            {
                var selectedRoom = view.GetRow(view.FocusedRowHandle) as RoomViewModel;

                if (selectedRoom != null)
                {
                    _viewModel.ShowCommand.Execute(selectedRoom);
                }


            };

            /// Assign the editor to the column and add it to the Grid's repository
            gridControl.RepositoryItems.Add(btnPreview);
            colPreview.ColumnEdit = btnPreview;
            /// Ensure the button is always visible
            colPreview.ShowButtonMode = DevExpress.XtraGrid.Views.Base.ShowButtonModeEnum.ShowAlways;


            /// COLUMN 2: NUMBER 
            GridColumn colNum = view.Columns.AddField("Number");
            colNum.Visible = true;
            colNum.Caption = "Number";
            colNum.FieldName = "Number"; // Binds to the Number property


            ///  COLUMN 3: NAME 
            GridColumn colName = view.Columns.AddField("Name");
            colName.Visible = true;
            colName.Caption = "Name";
            colName.FieldName = "Name"; // Binds to the Name property


            ///  COLUMN 4: AREA 
            GridColumn colArea = view.Columns.AddField("Area");
            colArea.Visible = true;
            colArea.Caption = "Area (SF)";
            colArea.FieldName = "Area"; // Binds to the Area property


            ///  COLUMN 5: VOLUME 
            GridColumn colVol = view.Columns.AddField("Volume");
            colVol.Visible = true;
            colVol.Caption = "Volume (CF)";
            colVol.FieldName = "Volume"; // Binds to the Volume property


            ///  COLUMN 6: Material (Combo Box)

            GridColumn colMat = view.Columns.AddField("FloorMaterial");
            colMat.Visible = true;
            colMat.Caption = "Floor Material";
            colMat.FieldName = "FloorMaterial";
            colMat.Width = 120;
            colMat.FieldName = "SelectedMaterial";

            RepositoryItemLookUpEdit riCombo = new RepositoryItemLookUpEdit();
            riCombo.DataSource = _viewModel.Materials;

            riCombo.DisplayMember = "Name";
            riCombo.ValueMember = "Name";

            riCombo.NullText = "Select Material";
            riCombo.Columns.Clear();
            riCombo.Columns.Add(new LookUpColumnInfo("Name", "Material"));

            gridControl.RepositoryItems.Add(riCombo);
            colMat.ColumnEdit = riCombo;


            /// NEW: 7. Floor Thickness 
            GridColumn colThick = view.Columns.AddField("FloorThickness");
            colThick.Visible = true;
            colThick.Caption = "Thickness (Inch)";
            colThick.FieldName = "FloorThickness"; // Binds to properties in Step 1

            RepositoryItemTextEdit riText = new RepositoryItemTextEdit();
            riText.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            riText.Mask.EditMask = "n2"; // 2 decimal places
            riText.Mask.UseMaskAsDisplayFormat = true;

            gridControl.RepositoryItems.Add(riText);
            colThick.ColumnEdit = riText;

            // Set the display order
            colNum.VisibleIndex = 1;
            colName.VisibleIndex = 2;
            colArea.VisibleIndex = 3;
            colVol.VisibleIndex = 4;
            colMat.VisibleIndex = 5;
            colThick.VisibleIndex = 6;

        }

        #endregion


    }
}