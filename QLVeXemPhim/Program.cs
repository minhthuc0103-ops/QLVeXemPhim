using QLVeXemPhim.Forms;

namespace QLVeXemPhim
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Đăng nhập -> form chính; bấm "Đăng xuất" thì quay lại form đăng nhập
            while (true)
            {
                using (var dangNhap = new FrmDangNhap())
                {
                    if (dangNhap.ShowDialog() != DialogResult.OK) break;
                }

                var main = new FrmMain();
                Application.Run(main);
                if (!main.DaDangXuat) break;
            }
        }
    }
}
