using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace otobüs_bilet_otomasyonu_Simay_Gür_20232452014
{

    public class comboBox_renk : GroupBox
    {

       
            public Color BorderColor { get; set; } = Color.Gray;
            public Color HeaderTextColor { get; set; } = Color.Black;
            public Color LastLetterColor { get; set; } = Color.Red;

            public string HeaderText { get; set; } = "Group Başlığı";

            public comboBox_renk()
            {
                this.Padding = new Padding(10);  // İçerideki mesafeyi ayarlayalım
                this.AutoSize = true;
                this.Text = "";  // Standart başlık yazısını kaldırıyoruz
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                Graphics g = e.Graphics;
                g.Clear(this.BackColor);

                Font font = this.Font;
                int textPadding = 6;
                Size textSize = TextRenderer.MeasureText(HeaderText, font);
                Rectangle textRect = new Rectangle(textPadding, 0, textSize.Width, textSize.Height);

                // Border çiz (başlığın solundan sonra devam ediyor)
                Pen borderPen = new Pen(BorderColor);
                int borderY = textRect.Height / 2;

                g.DrawLine(borderPen, 0, borderY, textRect.Left - 2, borderY); // soldan başlığa kadar
                g.DrawLine(borderPen, textRect.Right + 2, borderY, this.Width - 1, borderY); // başlıktan sağa kadar
                g.DrawLine(borderPen, 0, borderY, 0, this.Height - 1); // sol çizgi
                g.DrawLine(borderPen, this.Width - 1, borderY, this.Width - 1, this.Height - 1); // sağ çizgi
                g.DrawLine(borderPen, 0, this.Height - 1, this.Width - 1, this.Height - 1); // alt çizgi

                // Başlık yazısını çiz (son harfi farklı renkte)
                if (HeaderText.Length > 1)
                {
                    string mainText = HeaderText.Substring(0, HeaderText.Length - 1);
                    string lastChar = HeaderText.Substring(HeaderText.Length - 1);

                    TextRenderer.DrawText(g, mainText, font, new Point(textPadding, 0), HeaderTextColor);
                    Size mainSize = TextRenderer.MeasureText(mainText, font);
                    TextRenderer.DrawText(g, lastChar, font, new Point(textPadding + mainSize.Width - 6, 0), LastLetterColor);
                }
                else
                {
                    TextRenderer.DrawText(g, HeaderText, font, new Point(textPadding, 0), LastLetterColor);
                }

                // İçerik alanı
                Rectangle contentRect = new Rectangle(1, textSize.Height + 5, this.Width - 2, this.Height - textSize.Height - 2);
                ControlPaint.DrawFocusRectangle(g, contentRect);
            }
        }

    }


