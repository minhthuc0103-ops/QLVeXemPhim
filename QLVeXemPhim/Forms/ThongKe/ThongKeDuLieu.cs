using System.Data;
using MySqlConnector;
using QLVeXemPhim.Data;

namespace QLVeXemPhim.Forms.ThongKe
{
    internal sealed class KetQuaThongKe
    {
        public DataTable TheoNgay { get; init; }
        public DataTable TheoThang { get; init; }
        public DataTable TheoPhim { get; init; }
        public decimal TongThang { get; init; }
        public decimal TongNam => TheoThang.AsEnumerable().Sum(r => r.Field<decimal>("DoanhThu"));
    }

    internal static class ThongKeDuLieu
    {
        public static KetQuaThongKe Doc(int thang, int nam)
        {
            var dauThang = new DateTime(nam, thang, 1);
            using var conn = Db.MoKetNoi();
            // Cùng một snapshot để số liệu không lệch khi có người thanh toán trong lúc đọc.
            using var tran = conn.BeginTransaction(IsolationLevel.RepeatableRead);
            var ngay = DocBang(conn, tran,
                "SELECT Ngay, DoanhThu FROM v_DoanhThuTheoNgay WHERE Ngay >= @dau AND Ngay < @cuoi ORDER BY Ngay",
                Db.P("@dau", dauThang), Db.P("@cuoi", dauThang.AddMonths(1)));
            var cacThang = DocBang(conn, tran,
                "SELECT Thang, DoanhThu FROM v_DoanhThuTheoThang WHERE Nam = @nam ORDER BY Thang",
                Db.P("@nam", nam));
            var phim = DocBang(conn, tran,
                "SELECT MaPhim, TenPhim, SoVe, DoanhThu FROM v_DoanhThuTheoPhim ORDER BY DoanhThu DESC, MaPhim");
            using var cmd = new MySqlCommand("SELECT fn_DoanhThuThang(@thang, @nam)", conn, tran);
            cmd.Parameters.AddRange(new[] { Db.P("@thang", thang), Db.P("@nam", nam) });
            var tong = Convert.ToDecimal(cmd.ExecuteScalar());
            tran.Commit();
            return new KetQuaThongKe
            {
                TheoNgay = TaoNgay(thang, nam, ngay),
                TheoThang = TaoThang(cacThang),
                TheoPhim = phim,
                TongThang = tong
            };
        }

        private static DataTable DocBang(MySqlConnection conn, MySqlTransaction tran,
            string sql, params MySqlParameter[] thamSo)
        {
            using var cmd = new MySqlCommand(sql, conn, tran);
            cmd.Parameters.AddRange(thamSo);
            using var reader = cmd.ExecuteReader();
            var bang = new DataTable();
            bang.Load(reader);
            return bang;
        }

        public static DataTable TaoNgay(int thang, int nam, DataTable duLieu)
        {
            var map = duLieu.AsEnumerable().ToDictionary(
                r => Convert.ToDateTime(r["Ngay"]).Date, r => Convert.ToDecimal(r["DoanhThu"]));
            var bang = new DataTable();
            bang.Columns.Add("Ngay", typeof(DateTime));
            bang.Columns.Add("DoanhThu", typeof(decimal));
            for (var ngay = 1; ngay <= DateTime.DaysInMonth(nam, thang); ngay++)
            {
                var moc = new DateTime(nam, thang, ngay);
                bang.Rows.Add(moc, map.TryGetValue(moc, out var tien) ? tien : 0m);
            }
            return bang;
        }

        public static DataTable TaoThang(DataTable duLieu)
        {
            var map = duLieu.AsEnumerable().ToDictionary(
                r => Convert.ToInt32(r["Thang"]), r => Convert.ToDecimal(r["DoanhThu"]));
            var bang = new DataTable();
            bang.Columns.Add("Thang", typeof(int));
            bang.Columns.Add("DoanhThu", typeof(decimal));
            for (var thang = 1; thang <= 12; thang++)
                bang.Rows.Add(thang, map.TryGetValue(thang, out var tien) ? tien : 0m);
            return bang;
        }
    }
}
