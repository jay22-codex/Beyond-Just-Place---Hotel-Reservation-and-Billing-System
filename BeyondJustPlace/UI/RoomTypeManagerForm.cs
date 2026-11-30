using System;
using System.Data;
using System.Windows.Forms;
using BusinessLogic;

namespace UI
{
    public sealed partial class RoomTypeManagerForm : Form
    {
        private readonly HotelEnhancementService service = new HotelEnhancementService();
        private int selectedId;

        public RoomTypeManagerForm()
        {
            InitializeComponent();
            UiPolish.Apply(this);
            grid.SelectionChanged += (s, e) => LoadSelection();
            btnNew.Click += (s, e) => ClearEditor();
            btnSave.Click += (s, e) => TryAction(() =>
            {
                service.SaveRoomType(selectedId, name.Text, rate.Value,
                    (int)capacity.Value, (int)beds.Value, (int)size.Value,
                    fee.Value, description.Text, active.Checked, amenities.Text);
                RefreshGrid();
            });
            btnToggle.Click += (s, e) => TryAction(() =>
            {
                if (selectedId <= 0)
                    throw new InvalidOperationException("Select a room type first.");
                service.SetRoomTypeActive(selectedId, !active.Checked);
                RefreshGrid();
            });
            btnClose.Click += (s, e) => Close();
            Shown += (s, e) => TryAction(RefreshGrid);
            ClearEditor();
        }

        private void ClearEditor()
        {selectedId=0;name.Clear();rate.Value=0;capacity.Value=2;beds.Value=1;size.Value=24;fee.Value=ReservationDetailsService.FixedReservationFee;description.Clear();amenities.Clear();active.Checked=true;grid.ClearSelection();}
        private void RefreshGrid()
        {
            grid.DataSource=service.GetRoomTypes(true);
            if(grid.Columns.Contains("RoomTypeId"))grid.Columns["RoomTypeId"].Visible=false;
            if(grid.Columns.Contains("Description"))grid.Columns["Description"].Visible=false;
            if(grid.Columns.Contains("Amenities"))grid.Columns["Amenities"].Visible=false;
            grid.ClearSelection();
        }
        private void LoadSelection()
        {
            DataRowView row=grid.CurrentRow==null?null:grid.CurrentRow.DataBoundItem as DataRowView;
            if(row==null || grid.SelectedRows.Count==0)return;
            selectedId=Convert.ToInt32(row["RoomTypeId"]);
            name.Text=Convert.ToString(row["TypeName"]);
            rate.Value=Convert.ToDecimal(row["Rate"]);
            capacity.Value=Convert.ToDecimal(row["Capacity"]);
            beds.Value=Convert.ToDecimal(row["BedCount"]);
            size.Value=Convert.ToDecimal(row["SizeSqm"]);
            fee.Value=ReservationDetailsService.FixedReservationFee;
            description.Text=Convert.ToString(row["Description"]);
            amenities.Text=Convert.ToString(row["Amenities"]);
            active.Checked=Convert.ToBoolean(row["IsActive"]);
        }
        private void TryAction(Action action)
        {try{action();}catch(Exception ex){MessageBox.Show(ex.Message,"Room Type Setup",MessageBoxButtons.OK,MessageBoxIcon.Error);}}
    }
}
