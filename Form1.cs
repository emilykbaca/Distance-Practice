// Programmer Emily Baca
// CIS 3000
// 



using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Distance_Practice
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void fiveButton_Click(object sender, EventArgs e)
        {
            try 
            {
                displayLabel.Text = "Distance:" + double.Parse(entryTextbox.Text) * 5;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void eightButton_Click(object sender, EventArgs e)
        {
            displayLabel.Text = "Distance:" + double.Parse(entryTextbox.Text) * 8;
        }

        private void tenButton_Click(object sender, EventArgs e)
        {
            displayLabel.Text = "Distance:" + double.Parse(entryTextbox.Text) * 10;
        }
    }
}
