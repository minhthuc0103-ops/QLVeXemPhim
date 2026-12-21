using System.Drawing.Drawing2D;
using System.Globalization;

namespace QLVeXemPhim.Forms.ThongKe
{
    // Biểu đồ cột bằng GDI+ có sẵn trong WinForms, không cần thêm NuGet.
    public sealed class BieuDoDoanhThu : ScrollableControl
    {
        private KeyValuePair<string, decimal>[] _cot = Array.Empty<KeyValuePair<string, decimal>>();
        private readonly ToolTip _goiY = new ToolTip();
        private string _tieuDe = "Doanh thu (đồng)";
        private int _cotDangTro = -1;
        private int _rongCotToiThieu = 68;
        private static readonly CultureInfo Vi = CultureInfo.GetCultureInfo("vi-VN");

        public BieuDoDoanhThu()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            AutoScroll = true;
            BackColor = Color.White;
            AccessibleName = "Biểu đồ doanh thu";
        }

        public void CapNhat(string tieuDe, IEnumerable<KeyValuePair<string, decimal>> cacCot,
            int rongCotToiThieu = 68)
        {
            _tieuDe = tieuDe;
            _cot = cacCot.ToArray();
            _rongCotToiThieu = Math.Max(28, rongCotToiThieu);
            _cotDangTro = -1;
            _goiY.SetToolTip(this, "");
            AutoScrollMinSize = new Size(_cot.Length * _rongCotToiThieu + 125, 0);
            AutoScrollPosition = Point.Empty;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var font = new Font("Segoe UI", 9F);
            using var titleFont = new Font("Segoe UI", 10F, FontStyle.Bold);
            using var textBrush = new SolidBrush(Color.FromArgb(36, 55, 70));
            g.DrawString(_tieuDe, titleFont, textBrush, 12, 8);
            if (_cot.Length == 0 || _cot.All(c => c.Value == 0))
            {
                g.DrawString("Chưa có doanh thu trong phạm vi này.", font, textBrush, 16, 60);
                return;
            }
            if (ClientSize.Height < 130 || ClientSize.Width < 150) return;

            g.TranslateTransform(AutoScrollPosition.X, 0);
            var trai = 95f;
            var tren = 54f;
            var rong = Math.Max(ClientSize.Width - 125f, _cot.Length * (float)_rongCotToiThieu);
            var cao = ClientSize.Height - 115f;
            var nho = Math.Min(0m, _cot.Min(c => c.Value));
            var lon = Math.Max(0m, _cot.Max(c => c.Value));
            var khoang = lon - nho;
            float Y(decimal tien) => tren + cao * (float)((lon - tien) / khoang);

            using var gridPen = new Pen(Color.FromArgb(225, 232, 238));
            using var axisPen = new Pen(Color.FromArgb(110, 125, 140));
            using var barBrush = new SolidBrush(Color.FromArgb(30, 123, 162));
            using var negativeBrush = new SolidBrush(Color.Firebrick);
            for (var i = 0; i <= 4; i++)
            {
                var tien = nho + khoang * i / 4;
                var y = Y(tien);
                g.DrawLine(gridPen, trai, y, trai + rong, y);
                var nhan = tien.ToString("N0", Vi);
                g.DrawString(nhan, font, textBrush, trai - g.MeasureString(nhan, font).Width - 7, y - 8);
            }
            var goc = Y(0);
            g.DrawLine(axisPen, trai, goc, trai + rong, goc);
            var buoc = rong / _cot.Length;
            for (var i = 0; i < _cot.Length; i++)
            {
                var cot = _cot[i];
                var x = trai + i * buoc + buoc * 0.2f;
                var y = Y(cot.Value);
                var h = Math.Abs(goc - y);
                if (h > 0)
                    g.FillRectangle(cot.Value >= 0 ? barBrush : negativeBrush,
                        x, Math.Min(y, goc), buoc * 0.6f, h);

                if (cot.Value != 0 && buoc >= 60)
                {
                    var so = cot.Value.ToString("N0", Vi);
                    var canh = trai + (i + 0.5f) * buoc - g.MeasureString(so, font).Width / 2;
                    g.DrawString(so, font, textBrush, canh, cot.Value >= 0 ? y - 20 : y + 3);
                }
                var kyTu = Math.Max(2, (int)(buoc / 7));
                var nhan = cot.Key.Length > kyTu ? cot.Key.Substring(0, kyTu - 1) + "…" : cot.Key;
                using var giua = new StringFormat { Alignment = StringAlignment.Center };
                g.DrawString(nhan, font, textBrush,
                    new RectangleF(trai + i * buoc, tren + cao + 8, buoc, 38), giua);
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_cot.Length == 0) return;
            var rong = Math.Max(ClientSize.Width - 125f, _cot.Length * (float)_rongCotToiThieu);
            var index = (int)Math.Floor((e.X - AutoScrollPosition.X - 95f) / (rong / _cot.Length));
            if (index == _cotDangTro) return;
            _cotDangTro = index;
            _goiY.SetToolTip(this, index >= 0 && index < _cot.Length
                ? $"{_cot[index].Key}: {_cot[index].Value.ToString("N0", Vi)} đồng" : "");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _goiY.Dispose();
            base.Dispose(disposing);
        }
    }
}
