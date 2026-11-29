using System;
using System.Windows.Forms;
using BusinessLogic;

namespace UI
{
    public partial class GuestAccountForm : Form
    {
        private readonly CustomerAccountService customerService = new CustomerAccountService();

        public GuestAccountForm()
        {
            InitializeComponent();
            btnCancel.Click += (s,e) => Close();
            btnSignIn.Click += (s,e) => SignIn();
            btnRegister.Click += (s,e) => Register();
            this.AcceptButton = btnSignIn;
            tabs.SelectedIndexChanged += (s,e) => AcceptButton = tabs.SelectedIndex == 0 ? btnSignIn : btnRegister;
        }

        private void SignIn()
        {
            try
            {
                btnSignIn.Enabled=false;
                CustomerAccountProfile profile = customerService.SignIn(txtLoginEmail.Text,txtLoginPassword.Text);
                GuestCustomerSession.SignIn(profile);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch(Exception ex)
            {
                MessageBox.Show(this,ex.Message,"Guest sign in",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            }
            finally{if(!IsDisposed)btnSignIn.Enabled=true;}
        }

        private void Register()
        {
            try
            {
                btnRegister.Enabled=false;
                CustomerAccountProfile profile=customerService.Register(
                    txtRegisterName.Text,txtRegisterContact.Text,txtRegisterEmail.Text,
                    txtRegisterPassword.Text,txtRegisterConfirm.Text);
                GuestCustomerSession.SignIn(profile);
                DialogResult=DialogResult.OK;
                Close();
            }
            catch(Exception ex)
            {
                MessageBox.Show(this,ex.Message,"Create guest account",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            }
            finally{if(!IsDisposed)btnRegister.Enabled=true;}
        }
    }
}
