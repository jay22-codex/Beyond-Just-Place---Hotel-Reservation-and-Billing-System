using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    partial class RoomInfoDialog
    {
        private System.ComponentModel.IContainer components=null;
        private Panel header;
        private PictureBox roomPhoto;
        private Label lblTitle,lblSubtitle,lblSpecs,lblDescription,lblAmenitiesTitle,lblRate,lblDeposit,lblAvailable;
        private ListBox listAmenities;
        private Button btnClose;

        protected override void Dispose(bool disposing)
        {if(disposing && components!=null)components.Dispose();base.Dispose(disposing);}

        private void InitializeComponent()
        {
            this.header=new Panel();
            this.lblTitle=new Label();
            this.lblSubtitle=new Label();
            this.roomPhoto=new PictureBox();
            this.lblSpecs=new Label();
            this.lblDescription=new Label();
            this.lblAmenitiesTitle=new Label();
            this.listAmenities=new ListBox();
            this.lblRate=new Label();
            this.lblDeposit=new Label();
            this.lblAvailable=new Label();
            this.btnClose=new Button();
            ((System.ComponentModel.ISupportInitialize)(this.roomPhoto)).BeginInit();
            this.SuspendLayout();

            this.header.Name="header";
            this.header.Dock=DockStyle.Top;
            this.header.BackColor=Color.FromArgb(255,90,77);
            this.header.Height=93;
            this.lblTitle.Name="lblTitle";
            this.lblTitle.Text="Room information";
            this.lblTitle.Font=new Font("Segoe UI",19F,FontStyle.Bold);
            this.lblTitle.ForeColor=Color.White;
            this.lblTitle.SetBounds(26,11,770,43);
            this.lblSubtitle.Name="lblSubtitle";
            this.lblSubtitle.Text="Know your room before booking";
            this.lblSubtitle.Font=new Font("Segoe UI",10F);
            this.lblSubtitle.ForeColor=Color.FromArgb(255,238,235);
            this.lblSubtitle.SetBounds(28,54,750,25);
            this.header.Controls.Add(this.lblTitle);
            this.header.Controls.Add(this.lblSubtitle);

            this.roomPhoto.Name="roomPhoto";
            this.roomPhoto.SetBounds(22,119,365,290);
            this.roomPhoto.SizeMode=PictureBoxSizeMode.Zoom;
            this.roomPhoto.BackColor=Color.FromArgb(234,231,247);
            this.roomPhoto.BorderStyle=BorderStyle.FixedSingle;
            this.lblSpecs.Name="lblSpecs";
            this.lblSpecs.Text="Beds / Capacity / Size";
            this.lblSpecs.Font=new Font("Segoe UI",11F,FontStyle.Bold);
            this.lblSpecs.SetBounds(410,123,425,51);
            this.lblDescription.Name="lblDescription";
            this.lblDescription.Text="Description provided by the hotel";
            this.lblDescription.Font=new Font("Segoe UI",11F);
            this.lblDescription.SetBounds(410,173,415,88);
            this.lblDescription.ForeColor=Color.FromArgb(65,65,76);
            this.lblAmenitiesTitle.Name="lblAmenitiesTitle";
            this.lblAmenitiesTitle.Text="Room amenities";
            this.lblAmenitiesTitle.Font=new Font("Segoe UI",12F,FontStyle.Bold);
            this.lblAmenitiesTitle.SetBounds(410,268,390,33);
            this.listAmenities.Name="listAmenities";
            this.listAmenities.SetBounds(410,304,415,153);
            this.listAmenities.BorderStyle=BorderStyle.None;
            this.listAmenities.Font=new Font("Segoe UI",10F);
            this.listAmenities.ItemHeight=20;
            this.lblRate.Name="lblRate";
            this.lblRate.Text="PHP 0.00 / night";
            this.lblRate.Font=new Font("Segoe UI",16F,FontStyle.Bold);
            this.lblRate.SetBounds(22,433,365,37);
            this.lblRate.ForeColor=Color.FromArgb(255,90,77);
            this.lblDeposit.Name="lblDeposit";
            this.lblDeposit.Text="Reservation fee per booking: PHP 1,000.00";
            this.lblDeposit.Font=new Font("Segoe UI",10F);
            this.lblDeposit.SetBounds(22,475,355,29);
            this.lblAvailable.Name="lblAvailable";
            this.lblAvailable.Text="Availability is based on your selected dates";
            this.lblAvailable.Font=new Font("Segoe UI",10F,FontStyle.Bold);
            this.lblAvailable.ForeColor=Color.FromArgb(31,129,75);
            this.lblAvailable.SetBounds(410,470,408,37);
            this.btnClose.Name="btnClose";
            this.btnClose.Text="Back to rooms";
            this.btnClose.SetBounds(637,523,190,43);
            this.btnClose.BackColor=Color.FromArgb(255,90,77);
            this.btnClose.ForeColor=Color.White;
            this.btnClose.FlatStyle=FlatStyle.Flat;
            this.btnClose.UseVisualStyleBackColor=false;
            this.Controls.Add(this.roomPhoto);
            this.Controls.Add(this.lblSpecs);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.lblAmenitiesTitle);
            this.Controls.Add(this.listAmenities);
            this.Controls.Add(this.lblRate);
            this.Controls.Add(this.lblDeposit);
            this.Controls.Add(this.lblAvailable);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.header);
            this.Text="Beyond Just Place - Room details";
            this.Name="RoomInfoDialog";
            this.Font=new Font("Segoe UI",10F);
            this.ClientSize=new Size(850,592);
            this.BackColor=Color.White;
            this.StartPosition=FormStartPosition.CenterParent;
            this.FormBorderStyle=FormBorderStyle.FixedDialog;
            this.MaximizeBox=false;
            ((System.ComponentModel.ISupportInitialize)(this.roomPhoto)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
