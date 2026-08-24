using System;
using System.Drawing;
using System.Drawing.Text;
using System.Windows.Forms;

namespace Tools
{
    public class CustomFont
    {
        private static CustomFont instance;
        private PrivateFontCollection PfC;
        public FontFamily FontFamily { get; private set; }

        private CustomFont()
        {
            PfC = new PrivateFontCollection();
            try
            {
                PfC.AddFontFile("Cairo.ttf");
                if (PfC.Families.Length > 0)
                {
                    FontFamily = PfC.Families[0];
                }
                else
                {
                    throw new Exception("لم يتم تحميل الخط بنجاح.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل الخط: " + ex.Message);
            }
        }

        public static CustomFont Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new CustomFont();
                }
                return instance;
            }
        }
    }

    public class Clabel : Label
    {
        public Clabel()
        {
            if (CustomFont.Instance.FontFamily != null)
            {
                this.Font = new Font(CustomFont.Instance.FontFamily, this.Font.Size, this.Font.Style);
            }
            ForeColor = Color.FromArgb(58, 56, 56);
            AutoSize = true;
        }

        public void SetFont(int fontSize)
        {
            if (CustomFont.Instance.FontFamily != null)
            {
                this.Font = new Font(CustomFont.Instance.FontFamily, fontSize, this.Font.Style);
            }
        }
    }
    public class CDataGridView : DataGridView
    {
        public CDataGridView()
        {
            if (CustomFont.Instance.FontFamily != null)
            {
                ColumnHeadersDefaultCellStyle.Font = new Font(CustomFont.Instance.FontFamily, 12);
                DefaultCellStyle.Font = new Font(CustomFont.Instance.FontFamily, 10);
            }
            ForeColor = Color.FromArgb(58, 56, 56);
            ReadOnly = true;
            RightToLeft = RightToLeft.Yes;
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            ColumnHeadersHeight = 35;
            GridColor = SystemColors.ControlDarkDark;
        }
    }
    public class CTextBox : TextBox
    {
        public CTextBox()
        {
            if (CustomFont.Instance.FontFamily != null)
            {
                this.Font = new Font(CustomFont.Instance.FontFamily, this.Font.Size, this.Font.Style);
            }
            ForeColor = Color.FromArgb(58, 56, 56);
            AutoSize = true;

            this.MouseEnter += (s, e) =>
            {
                if (s is CTextBox)
                {
                    ((CTextBox)s).BackColor = Color.LightBlue;
                }
            };
            this.MouseLeave += (s, e) =>
            {
                if (s is CTextBox)
                {
                    ((CTextBox)s).BackColor = Color.White;
                }
            };
        }

        public void SetFont(int fontSize)
        {
            if (CustomFont.Instance.FontFamily != null)
            {
                this.Font = new Font(CustomFont.Instance.FontFamily, fontSize, this.Font.Style);
            }
        }
    }
    public class CRichTextBox : RichTextBox
    {
        public CRichTextBox()
        {
            if (CustomFont.Instance.FontFamily != null)
            {
                this.Font = new Font(CustomFont.Instance.FontFamily, this.Font.Size, this.Font.Style);
            }
            ForeColor = Color.FromArgb(58, 56, 56);
            AutoSize = true;
        }

        public void SetFont(int fontSize)
        {
            if (CustomFont.Instance.FontFamily != null)
            {
                this.Font = new Font(CustomFont.Instance.FontFamily, fontSize, this.Font.Style);
            }
        }
    }
    public class CButton : Button
    {
        public CButton()
        {
            if (CustomFont.Instance.FontFamily != null)
            {
                this.Font = new Font(CustomFont.Instance.FontFamily, this.Font.Size, FontStyle.Bold);
            }
            ForeColor = Color.White;
            BackColor = Color.FromArgb(6, 123, 164);
            FlatStyle = FlatStyle.Flat;

            this.MouseHover += (s, e) =>
            {
                if (s is CButton)
                {
                    ((CButton)s).BackColor = Color.White;
                    ((CButton)s).FlatStyle = FlatStyle.System;
                }
            };
            this.MouseLeave += (s, e) =>
            {
                if (s is CButton)
                {
                    ((CButton)s).BackColor = Color.FromArgb(6, 123, 164);
                    ((CButton)s).FlatStyle = FlatStyle.Flat;
                }
            };
        }

        public void SetFont(int fontSize)
        {
            if (CustomFont.Instance.FontFamily != null)
            {
                this.Font = new Font(CustomFont.Instance.FontFamily, fontSize, this.Font.Style);
            }
        }
    }
    public class characterTextBox : CTextBox
    {
        public characterTextBox()
        {
            this.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
                {
                    e.Handled = true; // منع الإدخال غير المسموح به
                }
            };
        }
    }
    public class NumericalTextBox : CTextBox
    {
        public NumericalTextBox()
        {
            this.KeyPress += (s, e) =>
            {
                if ((e.KeyChar < 48 || e.KeyChar > 57) && (e.KeyChar != 8))
                {
                    e.Handled = true; // منع الإدخال غير المسموح به
                }
            };
        }
    }
    public class CcheckBox : CheckBox
    {
        public CcheckBox()
        {
            if (CustomFont.Instance.FontFamily != null)
            {
                this.Font = new Font(CustomFont.Instance.FontFamily, this.Font.Size, this.Font.Style);
            }
            ForeColor = Color.FromArgb(58, 56, 56);
            AutoSize = true;
        }

        public void SetFont(int fontSize)
        {
            if (CustomFont.Instance.FontFamily != null)
            {
                this.Font = new Font(CustomFont.Instance.FontFamily, fontSize, this.Font.Style);
            }
        }
    }
    public class CcomoBox : ComboBox
    {
        public CcomoBox()
        {
            if (CustomFont.Instance.FontFamily != null)
            {
                this.Font = new Font(CustomFont.Instance.FontFamily, this.Font.Size, this.Font.Style);
            }
            ForeColor = Color.FromArgb(58, 56, 56);
            AutoSize = true;
            RightToLeft = RightToLeft.Yes;
        }

        public void SetFont(int fontSize)
        {
            if (CustomFont.Instance.FontFamily != null)
            {
                this.Font = new Font(CustomFont.Instance.FontFamily, fontSize, this.Font.Style);
            }
        }
    }
    public class CustomMenu : Panel
    {
        private FlowLayoutPanel itemContainer;

        public CustomMenu(int width, int height, Color backgroundColor)
        {
            this.Width = width;
            this.Height = height;
            this.BackColor = backgroundColor;
            this.AutoScroll = true;
            this.Left = Screen.PrimaryScreen.WorkingArea.Width - this.Width - 150;
            this.Top = 120;

            itemContainer = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                FlowDirection = FlowDirection.TopDown,
                AutoSize = true,
                WrapContents = false
            };

            this.Controls.Add(itemContainer);
        }

        public void AddItem(string text, string iconPath, EventHandler onClick)
        {
            Panel itemPanel = funcHelper.CreatePanel(new Size(this.Width - 5, 40), new Point(0, 0), Color.FromArgb(6, 123, 164));
            itemPanel.BorderStyle = BorderStyle.FixedSingle;

            PictureBox icon = funcHelper.CreatePictureBox(new Size(25, 25), new Point(5, 5), iconPath);
            Label lbl = funcHelper.CreateLabel(text, new Point(35, 5), 10, Color.White);

            itemPanel.Controls.Add(icon);
            itemPanel.Controls.Add(lbl);

            EventHandler clickHandler = (s, e) => onClick?.Invoke(s, e);
            itemPanel.Click += clickHandler;
            icon.Click += clickHandler;
            lbl.Click += clickHandler;

            itemPanel.MouseEnter += (s, e) => itemPanel.BackColor = Color.FromArgb(4, 162, 233);
            itemPanel.MouseLeave += (s, e) => itemPanel.BackColor = Color.FromArgb(6, 123, 164);
            itemContainer.Controls.Add(itemPanel);
        }
    }
    public class IconPanel : Panel
    {
        public string IconText { get; set; } // إضافة خاصية نص الأيقونة

        public IconPanel(string text, string iconPath, EventHandler onClick)
        {
            Size = new Size(273, 105);
            BackColor = Color.White;
            BorderStyle = BorderStyle.FixedSingle;

            IconText = text; // تخزين نص الأيقونة

            var icon = funcHelper.CreatePictureBox(new Size(60, 60), new Point(20, 25), iconPath);
            var lbl = funcHelper.CreateLabel(text, new Point(100, 30), 20, SystemColors.ControlDarkDark);

            Controls.AddRange(new Control[] { icon, lbl });

            EventHandler clickHandler = (s, e) => onClick?.Invoke(this, e);

            icon.Click += clickHandler;
            lbl.Click += clickHandler;
            Click += clickHandler;
        }
    }

}
