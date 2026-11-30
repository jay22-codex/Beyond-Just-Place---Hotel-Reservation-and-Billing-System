using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    partial class GuestAccountForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel header;
        private Label title, subtitle, loginEmailLabel, loginPasswordLabel;
        private Label registerNameLabel, registerContactLabel, registerEmailLabel, registerPasswordLabel, registerConfirmLabel;
        private TabControl tabs;
        private TabPage tabLogin, tabRegister;
        private TextBox txtLoginEmail, txtLoginPassword;
        private TextBox txtRegisterName, txtRegisterContact, txtRegisterEmail, txtRegisterPassword, txtRegisterConfirm;
        private Button btnSignIn, btnRegister, btnCancel;
        private Label lblLoginInfo, lblRegisterInfo;

        protected override void Dispose(bool disposing)
        {
            if(disposing && components != null)components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.header=new Panel();
            this.title=new Label();
            this.subtitle=new Label();
            this.tabs=new TabControl();
            this.tabLogin=new TabPage();
            this.tabRegister=new TabPage();
            this.loginEmailLabel=new Label();
            this.loginPasswordLabel=new Label();
            this.txtLoginEmail=new TextBox();
            this.txtLoginPassword=new TextBox();
            this.btnSignIn=new Button();
            this.lblLoginInfo=new Label();
            this.registerNameLabel=new Label();
            this.registerContactLabel=new Label();
            this.registerEmailLabel=new Label();
            this.registerPasswordLabel=new Label();
            this.registerConfirmLabel=new Label();
            this.txtRegisterName=new TextBox();
            this.txtRegisterContact=new TextBox();
            this.txtRegisterEmail=new TextBox();
            this.txtRegisterPassword=new TextBox();
            this.txtRegisterConfirm=new TextBox();
            this.btnRegister=new Button();
            this.lblRegisterInfo=new Label();
            this.btnCancel=new Button();
            this.SuspendLayout();

            this.header.Name="header";
            this.header.Dock=DockStyle.Top;
            this.header.Height=94;
            this.header.BackColor=Color.FromArgb(255,90,77);
            this.title.Name="title";
            this.title.Text="BEYOND JUST PLACE  •  Guest Account";
            this.title.Font=new Font("Segoe UI",18F,FontStyle.Bold);
            this.title.ForeColor=Color.White;
            this.title.SetBounds(28,12,620,42);
            this.subtitle.Name="subtitle";
            this.subtitle.Text="Sign in or register to secure your reservation";
            this.subtitle.Font=new Font("Segoe UI",10F);
            this.subtitle.ForeColor=Color.FromArgb(255,238,235);
            this.subtitle.SetBounds(30,57,600,25);
            this.header.Controls.Add(this.title);
            this.header.Controls.Add(this.subtitle);

            this.tabs.Name="tabs";
            this.tabs.Dock=DockStyle.Fill;
            this.tabs.Font=new Font("Segoe UI",11F);
            this.tabs.Padding=new Point(18,8);
            this.tabLogin.Name="tabLogin";
            this.tabLogin.Text="   Sign in   ";
            this.tabLogin.UseVisualStyleBackColor=true;
            this.tabRegister.Name="tabRegister";
            this.tabRegister.Text="   Create guest account   ";
            this.tabRegister.UseVisualStyleBackColor=true;
            this.tabRegister.AutoScroll=true;

            this.loginEmailLabel.Name="loginEmailLabel";
            this.loginEmailLabel.Text="Email address";
            this.loginEmailLabel.SetBounds(38,49,340,28);
            this.loginPasswordLabel.Name="loginPasswordLabel";
            this.loginPasswordLabel.Text="Password";
            this.loginPasswordLabel.SetBounds(38,136,340,28);
            this.txtLoginEmail.Name="txtLoginEmail";
            this.txtLoginEmail.AutoSize=false;
            this.txtLoginEmail.SetBounds(38,81,520,34);
            this.txtLoginEmail.BorderStyle=BorderStyle.FixedSingle;
            this.txtLoginEmail.Font=new Font("Segoe UI",12F);
            this.txtLoginPassword.Name="txtLoginPassword";
            this.txtLoginPassword.AutoSize=false;
            this.txtLoginPassword.SetBounds(38,169,520,34);
            this.txtLoginPassword.BorderStyle=BorderStyle.FixedSingle;
            this.txtLoginPassword.Font=new Font("Segoe UI",12F);
            this.txtLoginPassword.UseSystemPasswordChar=true;
            this.btnSignIn.Name="btnSignIn";
            this.btnSignIn.Text="Sign in to continue";
            this.btnSignIn.SetBounds(38,238,520,47);
            this.btnSignIn.BackColor=Color.FromArgb(255,90,77);
            this.btnSignIn.ForeColor=Color.White;
            this.btnSignIn.FlatStyle=FlatStyle.Flat;
            this.btnSignIn.UseVisualStyleBackColor=false;
            this.lblLoginInfo.Name="lblLoginInfo";
            this.lblLoginInfo.Text="This account is for hotel guests only. Staff use Staff Login.";
            this.lblLoginInfo.SetBounds(38,311,540,58);
            this.lblLoginInfo.ForeColor=Color.FromArgb(92,89,110);
            this.tabLogin.Controls.Add(this.loginEmailLabel);
            this.tabLogin.Controls.Add(this.txtLoginEmail);
            this.tabLogin.Controls.Add(this.loginPasswordLabel);
            this.tabLogin.Controls.Add(this.txtLoginPassword);
            this.tabLogin.Controls.Add(this.btnSignIn);
            this.tabLogin.Controls.Add(this.lblLoginInfo);

            this.registerNameLabel.Name="registerNameLabel";
            this.registerNameLabel.Text="Full name";
            this.registerNameLabel.SetBounds(36,10,520,22);
            this.txtRegisterName.Name="txtRegisterName";
            this.txtRegisterName.AutoSize=false;
            this.txtRegisterName.SetBounds(36,38,520,34);
            this.txtRegisterName.Font=new Font("Segoe UI",11F);
            this.txtRegisterName.BorderStyle=BorderStyle.FixedSingle;
            this.registerContactLabel.Name="registerContactLabel";
            this.registerContactLabel.Text="Contact number";
            this.registerContactLabel.SetBounds(36,79,520,22);
            this.txtRegisterContact.Name="txtRegisterContact";
            this.txtRegisterContact.AutoSize=false;
            this.txtRegisterContact.SetBounds(36,107,520,34);
            this.txtRegisterContact.Font=new Font("Segoe UI",11F);
            this.txtRegisterContact.BorderStyle=BorderStyle.FixedSingle;
            this.registerEmailLabel.Name="registerEmailLabel";
            this.registerEmailLabel.Text="Email address";
            this.registerEmailLabel.SetBounds(36,148,520,22);
            this.txtRegisterEmail.Name="txtRegisterEmail";
            this.txtRegisterEmail.AutoSize=false;
            this.txtRegisterEmail.SetBounds(36,176,520,34);
            this.txtRegisterEmail.Font=new Font("Segoe UI",11F);
            this.txtRegisterEmail.BorderStyle=BorderStyle.FixedSingle;
            this.registerPasswordLabel.Name="registerPasswordLabel";
            this.registerPasswordLabel.Text="Password (10+ characters, letters and numbers)";
            this.registerPasswordLabel.SetBounds(36,217,540,22);
            this.txtRegisterPassword.Name="txtRegisterPassword";
            this.txtRegisterPassword.AutoSize=false;
            this.txtRegisterPassword.SetBounds(36,245,520,34);
            this.txtRegisterPassword.Font=new Font("Segoe UI",11F);
            this.txtRegisterPassword.BorderStyle=BorderStyle.FixedSingle;
            this.txtRegisterPassword.UseSystemPasswordChar=true;
            this.registerConfirmLabel.Name="registerConfirmLabel";
            this.registerConfirmLabel.Text="Confirm password";
            this.registerConfirmLabel.SetBounds(36,286,520,22);
            this.txtRegisterConfirm.Name="txtRegisterConfirm";
            this.txtRegisterConfirm.AutoSize=false;
            this.txtRegisterConfirm.SetBounds(36,314,520,34);
            this.txtRegisterConfirm.Font=new Font("Segoe UI",11F);
            this.txtRegisterConfirm.BorderStyle=BorderStyle.FixedSingle;
            this.txtRegisterConfirm.UseSystemPasswordChar=true;
            this.btnRegister.Name="btnRegister";
            this.btnRegister.Text="Create account and sign in";
            this.btnRegister.SetBounds(36,367,520,44);
            this.btnRegister.BackColor=Color.FromArgb(255,90,77);
            this.btnRegister.ForeColor=Color.White;
            this.btnRegister.FlatStyle=FlatStyle.Flat;
            this.btnRegister.UseVisualStyleBackColor=false;
            this.lblRegisterInfo.Name="lblRegisterInfo";
            this.lblRegisterInfo.Text="Your personal details will be used for booking. Physical ID will be checked at the hotel.";
            this.lblRegisterInfo.SetBounds(36,425,530,55);
            this.lblRegisterInfo.ForeColor=Color.FromArgb(92,89,110);
            this.tabRegister.Controls.Add(this.registerNameLabel);
            this.tabRegister.Controls.Add(this.txtRegisterName);
            this.tabRegister.Controls.Add(this.registerContactLabel);
            this.tabRegister.Controls.Add(this.txtRegisterContact);
            this.tabRegister.Controls.Add(this.registerEmailLabel);
            this.tabRegister.Controls.Add(this.txtRegisterEmail);
            this.tabRegister.Controls.Add(this.registerPasswordLabel);
            this.tabRegister.Controls.Add(this.txtRegisterPassword);
            this.tabRegister.Controls.Add(this.registerConfirmLabel);
            this.tabRegister.Controls.Add(this.txtRegisterConfirm);
            this.tabRegister.Controls.Add(this.btnRegister);
            this.tabRegister.Controls.Add(this.lblRegisterInfo);
            this.tabs.TabPages.Add(this.tabLogin);
            this.tabs.TabPages.Add(this.tabRegister);

            this.btnCancel.Name="btnCancel";
            this.btnCancel.Text="Close";
            this.btnCancel.Dock=DockStyle.Bottom;
            this.btnCancel.Height=38;
            this.btnCancel.BackColor=Color.FromArgb(234,232,243);
            this.btnCancel.FlatStyle=FlatStyle.Flat;
            this.btnCancel.UseVisualStyleBackColor=false;
            this.Controls.Add(this.tabs);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.header);
            this.Text="Beyond Just Place - Guest login / registration";
            this.Name="GuestAccountForm";
            this.BackColor=Color.FromArgb(246,246,250);
            this.ClientSize=new Size(650,675);
            this.MinimumSize=new Size(630,650);
            this.FormBorderStyle=FormBorderStyle.FixedDialog;
            this.MaximizeBox=false;
            this.StartPosition=FormStartPosition.CenterParent;
            this.ResumeLayout(false);
        }
    }
}
