using System;
using System.Drawing;
using System.Windows.Forms;

namespace Rasid
{
    public class BaseForm : Form
    {
        public BaseForm()
        {
            this.Size = new Size(700, 400);
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
        }
    }
}
