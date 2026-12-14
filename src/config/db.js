// Kết nối MariaDB (thư viện mysql2 dùng được với MariaDB)
const mysql = require('mysql2/promise');

const pool = mysql.createPool({
  host: process.env.DB_HOST || '127.0.0.1',
  port: Number(process.env.DB_PORT) || 3307,
  user: process.env.DB_USER || 'root',
  password: process.env.DB_PASSWORD || '',
  database: process.env.DB_NAME || 'QLVeXemPhim',
  charset: 'utf8mb4',
  dateStrings: true,
  connectionLimit: 10,
});

module.exports = pool;
