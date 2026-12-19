using System;
using System.Data.SQLite;
using System.IO;

namespace LibreriaVisualFinal
{
    public static class Database
    {
        private static readonly string dbPath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "muestras.db");

        private static readonly string connectionString =
            "Data Source=" + dbPath + ";Version=3;";

        public static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(connectionString);
        }

        public static void Initialize()
        {
            if (!File.Exists(dbPath))
            {
                SQLiteConnection.CreateFile(dbPath);
            }

            using (SQLiteConnection conn = GetConnection())
            {
                conn.Open();

                string sqlTablas = @"
                CREATE TABLE IF NOT EXISTS TiposMuestra(
                    Id     INTEGER PRIMARY KEY AUTOINCREMENT,
                    Nombre TEXT NOT NULL,
                    Area   TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Muestras(
                    Id             INTEGER PRIMARY KEY AUTOINCREMENT,
                    Nombre         TEXT NOT NULL,
                    Codigo         TEXT NOT NULL UNIQUE,
                    FechaRecepcion TEXT NOT NULL,
                    TipoId         INTEGER NOT NULL,
                    Resultado      TEXT NOT NULL,
                    Reactivos      TEXT,
                    Observaciones  TEXT,
                    Urgente        INTEGER NOT NULL DEFAULT 0,
                    FOREIGN KEY(TipoId) REFERENCES TiposMuestra(Id)
                );";

                using (SQLiteCommand cmd = new SQLiteCommand(sqlTablas, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                using (SQLiteCommand cmd = new SQLiteCommand("SELECT COUNT(*) FROM TiposMuestra", conn))
                {
                    int cantidadTipos = Convert.ToInt32(cmd.ExecuteScalar());
                    if (cantidadTipos == 0)
                    {
                        Ejecutar(conn, @"INSERT INTO TiposMuestra (Nombre, Area) VALUES
                            ('Sangre','Hematología'),
                            ('Orina','Uroanálisis'),
                            ('Tejido','Histopatología'),
                            ('Saliva','Biología molecular');");

                        Ejecutar(conn, @"INSERT INTO Muestras
                            (Nombre,Codigo,FechaRecepcion,TipoId,Resultado,Reactivos,Observaciones,Urgente) VALUES
                            ('Hemograma paciente 184','LAB-2025-0418','2025-05-08',1,'Normal','EDTA','Hemograma completo dentro de los parámetros.',0),
                            ('Uroanálisis paciente 210','LAB-2025-0417','2025-05-08',2,'En revisión','Tira reactiva','Pendiente de revisión.',0),
                            ('Perfil lipídico 099','LAB-2025-0416','2025-05-07',1,'Crítico','EDTA','Valores fuera de rango.',0),
                            ('Biopsia tejido 032','LAB-2025-0415','2025-05-06',3,'Normal','Formol','Muestra en buen estado.',0),
                            ('Muestra saliva 077','LAB-2025-0414','2025-05-06',4,'Normal','Reactivo A','Sin incidencias.',0);");
                    }
                }
            }
        }

        private static void Ejecutar(SQLiteConnection conn, string sql)
        {
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
            {
                cmd.ExecuteNonQuery();
            }
        }
    }
}