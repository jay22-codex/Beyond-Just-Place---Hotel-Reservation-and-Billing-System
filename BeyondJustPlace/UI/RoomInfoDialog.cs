using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using BusinessLogic;

namespace UI
{
    public partial class RoomInfoDialog : Form
    {
        public RoomInfoDialog()
        {
            InitializeComponent();
            btnClose.Click += (s,e) => Close();
        }

        internal RoomInfoDialog(string roomType, DataRow definition, List<AvailableRoomInfo> availableRooms) : this()
        {
            lblTitle.Text = GuestBookingLook.RoomTitle(roomType);
            roomPhoto.Image=GuestBookingLook.Photo(roomType);
            lblSpecs.Text=Convert.ToInt32(definition["BedCount"]) + " bed(s)   |   " +
                "Up to " + Convert.ToInt32(definition["Capacity"]) + " guest(s)   |   " +
                Convert.ToInt32(definition["SizeSqm"]) + " m²";
            lblDescription.Text=Convert.ToString(definition["Description"]);
            listAmenities.Items.Clear();
            foreach(string amenity in Convert.ToString(definition["Amenities"])
                .Split(new[]{',',';'},StringSplitOptions.RemoveEmptyEntries)
                .Select(x=>x.Trim()).Where(x=>x.Length>0))
                listAmenities.Items.Add("✓  " + amenity);
            if(listAmenities.Items.Count==0)listAmenities.Items.Add("Ask the hotel about available facilities.");
            if(availableRooms.Count>0)
                lblRate.Text=GuestBookingLook.Money(availableRooms[0].RoomRate) + " / night";
            lblDeposit.Text="Reservation fee per booking: " + GuestBookingLook.Money(
                ReservationDetailsService.FixedReservationFee);
            lblAvailable.Text=availableRooms.Count + " room(s) available for your dates";
        }
    }
}
