using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace QuanLyNhaSach
{
    public partial class FormLoading : Form
    {
        public FormLoading()
        {
            InitializeComponent();
            timerLoading.Start();
        }

        private void timerLoading_Tick(object sender, EventArgs e)
        {
            if (prbLoading.Value < prbLoading.Maximum)
            {
                prbLoading.Value += 4;
                lblLoading.Text = $"Loading...{prbLoading.Value}%";
            }
            else
            {
                this.Hide();
                FormLogin formLogin = new FormLogin();
                formLogin.Show();
                timerLoading.Stop();
                
            }
        }
    }
}
