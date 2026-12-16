using System.Data;
using System.Text.Json;
using MySqlConnector;

namespace QLVeXemPhim.Data
{
    /// <summary>
    /// Lớp dùng chung để làm việc với MariaDB.
    /// Chuỗi kết nối đọc từ appsettings.json (mỗi máy sửa Port / Password cho khớp).
    /// </summary>
    public static class Db
    {
        public static string ConnectionString { get; }

        static Db()
        {
            var file = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            using var doc = JsonDocument.Parse(File.ReadAllText(file));
            ConnectionString = doc.RootElement.GetProperty("ConnectionStrings").GetProperty("MariaDB").GetString();
        }

        public static MySqlConnection MoKetNoi()
        {
            var conn = new MySqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }

        /// <summary>Tạo tham số nhanh: Db.P("@ma", 1)</summary>
        public static MySqlParameter P(string ten, object giaTri) => new MySqlParameter(ten, giaTri ?? DBNull.Value);

        /// <summary>SELECT / CALL trả về bảng (đổ vào DataGridView, ComboBox...)</summary>
        public static DataTable Query(string sql, params MySqlParameter[] thamSo)
        {
            using var conn = MoKetNoi();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddRange(thamSo);
            using var reader = cmd.ExecuteReader();
            var dt = new DataTable();
            dt.Load(reader);
            return dt;
        }

        /// <summary>INSERT / UPDATE / DELETE / CALL không trả dữ liệu. Trả về số dòng bị ảnh hưởng.</summary>
        public static int Execute(string sql, params MySqlParameter[] thamSo)
        {
            using var conn = MoKetNoi();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddRange(thamSo);
            return cmd.ExecuteNonQuery();
        }

        /// <summary>Lấy 1 giá trị (COUNT, SUM, function...)</summary>
        public static object Scalar(string sql, params MySqlParameter[] thamSo)
        {
            using var conn = MoKetNoi();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddRange(thamSo);
            return cmd.ExecuteScalar();
        }
    }
}
