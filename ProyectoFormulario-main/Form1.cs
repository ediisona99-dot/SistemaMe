using System;
using System.Windows.Forms;

namespace EventosWindowsForms
{
    public partial class Form1 : Form
    {
        private System.Windows.Forms.Timer timer;
        private int segundos = 0;

        public Form1()
        {
            InitializeComponent();

            timer = new System.Windows.Forms.Timer();
            timer.Interval = 1000;
            timer.Tick += Timer_Tick;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            segundos++;
        }
    }
}