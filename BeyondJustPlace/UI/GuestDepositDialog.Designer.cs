using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    partial class GuestDepositDialog
    {
        private System.ComponentModel.IContainer components=null;
        private Panel header;
        private Label lblTitle,lblAmount,lblCaution,lblReference;
        private PictureBox qrImage;
        private TextBox txtReference;
        private Button btnSubmit,btnCancel;
        protected override void Dispose(bool disposing)
        {if(disposing && components!=null)components.Dispose();base.Dispose(disposing);}
        private void InitializeComponent()
        {
            this.header=new Panel();
            this.lblTitle=new Label();
            this.lblAmount=new Label();
            this.lblCaution=new Label();
            this.lblReference=new Label();
            this.qrImage=new PictureBox();
            this.txtReference=new TextBox();
            this.btnSubmit=new Button();
            this.btnCancel=new Button();
            ((System.ComponentModel.ISupportInitialize)(this.qrImage)).BeginInit();
            this.SuspendLayout();
            this.header.Name="header";
            this.header.Dock=DockStyle.Top;
            this.header.Height=72;
            this.header.BackColor=Color.FromArgb(255,90,77);
            this.lblTitle.Name="lblTitle";
            this.lblTitle.Text="GCash • Reservation Deposit";
            this.lblTitle.Font=new Font("Segoe UI",17F,FontStyle.Bold);
            this.lblTitle.ForeColor=Color.White;
            this.lblTitle.SetBounds(22,13,520,40);
            this.header.Controls.Add(this.lblTitle);
            this.lblAmount.Name="lblAmount";
            this.lblAmount.Text="Reservation fee: PHP 1,000.00";
            this.lblAmount.Font=new Font("Segoe UI",14F,FontStyle.Bold);
            this.lblAmount.SetBounds(32,89,460,35);
            this.lblAmount.ForeColor=Color.FromArgb(65,55,117);
            this.qrImage.Name="qrImage";
            this.qrImage.SetBounds(135,139,280,275);
            this.qrImage.SizeMode=PictureBoxSizeMode.Zoom;
            this.qrImage.BackColor=Color.White;
            this.qrImage.BorderStyle=BorderStyle.FixedSingle;
            this.lblCaution.Name="lblCaution";
            this.lblCaution.Text="Enter the amount shown above in GCash and check the recipient. Submit the receipt reference. Staff must verify the transfer before it is credited.";
            this.lblCaution.Font=new Font("Segoe UI",10F);
            this.lblCaution.SetBounds(30,426,500,62);
            this.lblCaution.ForeColor=Color.FromArgb(83,77,99);
            this.lblReference.Name="lblReference";
            this.lblReference.Text="GCash transaction reference number";
            this.lblReference.SetBounds(32,496,475,27);
            this.lblReference.Font=new Font("Segoe UI",10F,FontStyle.Bold);
            this.txtReference.Name="txtReference";
            this.txtReference.SetBounds(32,525,475,35);
            this.txtReference.MaxLength=100;
            this.txtReference.Font=new Font("Segoe UI",12F);
            this.btnSubmit.Name="btnSubmit";
            this.btnSubmit.Text="Submit reference • Pending verification";
            this.btnSubmit.SetBounds(32,582,326,43);
            this.btnSubmit.BackColor=Color.FromArgb(255,90,77);
            this.btnSubmit.ForeColor=Color.White;
            this.btnSubmit.FlatStyle=FlatStyle.Flat;
            this.btnSubmit.UseVisualStyleBackColor=false;
            this.btnCancel.Name="btnCancel";
            this.btnCancel.Text="Cancel";
            this.btnCancel.SetBounds(370,582,137,43);
            this.btnCancel.BackColor=Color.FromArgb(233,231,243);
            this.btnCancel.FlatStyle=FlatStyle.Flat;
            this.btnCancel.UseVisualStyleBackColor=false;
            this.Controls.Add(this.lblAmount);
            this.Controls.Add(this.qrImage);
            this.Controls.Add(this.lblCaution);
            this.Controls.Add(this.lblReference);
            this.Controls.Add(this.txtReference);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.header);
            this.Text="Beyond Just Place - GCash deposit reference";
            this.Name="GuestDepositDialog";
            this.ClientSize=new Size(545,660);
            this.Font=new Font("Segoe UI",10F);
            this.BackColor=Color.FromArgb(246,246,250);
            this.StartPosition=FormStartPosition.CenterParent;
            this.FormBorderStyle=FormBorderStyle.FixedDialog;
            this.MaximizeBox=false;
            this.MinimizeBox=false;
            ((System.ComponentModel.ISupportInitialize)(this.qrImage)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
