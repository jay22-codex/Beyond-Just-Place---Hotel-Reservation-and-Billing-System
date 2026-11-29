using System;
using System.Windows.Forms;
using BusinessLogic;

namespace UI
{
    public partial class InitialSecuritySetupForm : Form
    {
        public InitialSecuritySetupForm()
        {
            InitializeComponent();
            btnSave.Click += Save_Click;
        }
        private void Save_Click(object sender,EventArgs e)
        {
            try
            {
                new AccountSecurityService().ConfigureInitialPasswords(
                    txtAdmin.Text,txtAdminConfirm.Text,txtFront.Text,txtFrontConfirm.Text);
                MessageBox.Show(this,"Staff account passwords saved securely.",
                    "Setup Complete",MessageBoxButtons.OK,MessageBoxIcon.Information);
                DialogResult=DialogResult.OK;
                Close();
            }
            catch(Exception ex)
            {
                MessageBox.Show(this,ex.Message,"Password Setup",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            }
        }
    }
}
