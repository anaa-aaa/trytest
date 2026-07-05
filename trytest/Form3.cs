using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace trytest
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void guna2CustomGradientPanel1_Paint(object sender, PaintEventArgs e)
        {
            guna2CustomGradientPanel1.FillColor = Color.FromArgb(120, 0, 0, 0); // 120 = semi-transparent
        }

        private void btnHide_Click(object sender, EventArgs e)
        {
            if (txtPassword.UseSystemPasswordChar == false)
            {
                txtPassword.UseSystemPasswordChar = true; //show password
                btnHide.BringToFront();
                btnHide.Text = "Show";
            }
            else
            {
                txtPassword.UseSystemPasswordChar = false; //hide password
                btnHide.BringToFront();
                btnHide.Text = "Hide";
            }

            
       
        }
    }
    }

