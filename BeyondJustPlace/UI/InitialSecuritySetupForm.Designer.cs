using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    partial class InitialSecuritySetupForm
    {
        private System.ComponentModel.IContainer components=null;
        private Label lblHeader,lblHint,lblAdmin,lblAdminConfirm,lblFront,lblFrontConfirm;
        private TextBox txtAdmin,txtAdminConfirm,txtFront,txtFrontConfirm;
        private Button btnSave;
        protected override void Dispose(bool disposing)
        {
            if(disposing && components!=null)components.Dispose();
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            this.lblHeader=new Label();this.lblHint=new Label();
            this.lblAdmin=new Label();this.lblAdminConfirm=new Label();
            this.lblFront=new Label();this.lblFrontConfirm=new Label();
            this.txtAdmin=new TextBox();this.txtAdminConfirm=new TextBox();
            this.txtFront=new TextBox();this.txtFrontConfirm=new TextBox();
            this.btnSave=new Button();
            this.SuspendLayout();
            this.BackColor=Color.FromArgb(241,239,249);
            this.ClientSize=new Size(585,470);
            this.FormBorderStyle=FormBorderStyle.FixedDialog;
            this.StartPosition=FormStartPosition.CenterScreen;
            this.MaximizeBox=false;this.MinimizeBox=false;
            this.Text="Beyond Just Place - First Launch Security";
            this.lblHeader.Name="lblHeader";this.lblHeader.Text="SET UP STAFF PASSWORDS";
            this.lblHeader.ForeColor=Color.White;this.lblHeader.BackColor=Color.FromArgb(76,61,135);
            this.lblHeader.Font=new Font("Arial",17F,FontStyle.Bold);
            this.lblHeader.SetBounds(0,0,585,75);this.lblHeader.TextAlign=ContentAlignment.MiddleCenter;
            this.lblHint.Name="lblHint";
            this.lblHint.Text="Required on this installation. Use different 12+ character passwords\nwith uppercase, lowercase, a number and a symbol.";
            this.lblHint.Font=new Font("Arial",10F);this.lblHint.SetBounds(26,89,535,50);
            this.lblAdmin.Name="lblAdmin";this.lblAdmin.Text="Admin password";this.lblAdmin.SetBounds(27,150,190,22);
            this.txtAdmin.Name="txtAdmin";this.txtAdmin.SetBounds(238,145,310,29);
            this.lblAdminConfirm.Name="lblAdminConfirm";this.lblAdminConfirm.Text="Confirm Admin password";this.lblAdminConfirm.SetBounds(27,200,200,22);
            this.txtAdminConfirm.Name="txtAdminConfirm";this.txtAdminConfirm.SetBounds(238,195,310,29);
            this.lblFront.Name="lblFront";this.lblFront.Text="Front Desk password";this.lblFront.SetBounds(27,250,200,22);
            this.txtFront.Name="txtFront";this.txtFront.SetBounds(238,245,310,29);
            this.lblFrontConfirm.Name="lblFrontConfirm";this.lblFrontConfirm.Text="Confirm Front Desk";this.lblFrontConfirm.SetBounds(27,300,200,22);
            this.txtFrontConfirm.Name="txtFrontConfirm";this.txtFrontConfirm.SetBounds(238,295,310,29);
            this.txtAdmin.UseSystemPasswordChar=true;
            this.txtAdminConfirm.UseSystemPasswordChar=true;
            this.txtFront.UseSystemPasswordChar=true;
            this.txtFrontConfirm.UseSystemPasswordChar=true;
            this.btnSave.Name="btnSave";this.btnSave.Text="Save Secure Passwords";
            this.btnSave.SetBounds(238,365,310,50);
            this.btnSave.BackColor=Color.FromArgb(128,128,255);
            this.btnSave.Font=new Font("Arial",11F,FontStyle.Bold);
            this.btnSave.UseVisualStyleBackColor=false;
            this.AcceptButton=this.btnSave;
            this.Controls.AddRange(new Control[]{lblHeader,lblHint,lblAdmin,lblAdminConfirm,lblFront,lblFrontConfirm,
                txtAdmin,txtAdminConfirm,txtFront,txtFrontConfirm,btnSave});
            this.ResumeLayout(false);
        }
    }
}
