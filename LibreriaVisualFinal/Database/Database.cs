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
                    VolumenMl      REAL NOT NULL DEFAULT 0,
                    FOREIGN KEY(TipoId) REFERENCES TiposMuestra(Id)
                );";

                using (SQLiteCommand cmd = new SQLiteCommand(sqlTablas, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                AsegurarColumnaVolumen(conn);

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
                            (Nombre,Codigo,FechaRecepcion,TipoId,Resultado,Reactivos,Observaciones,Urgente,VolumenMl) VALUES
                            ('Hemograma paciente 184','LAB-2025-0418','2025-05-08',1,'Normal','EDTA','Hemograma completo dentro de los parámetros.',0,4.5),
                            ('Uroanálisis paciente 210','LAB-2025-0417','2025-05-08',2,'En revisión','Tira reactiva','Pendiente de revisión.',0,10),
                            ('Perfil lipídico 099','LAB-2025-0416','2025-05-07',1,'Crítico','EDTA','Valores fuera de rango.',0,5),
                            ('Biopsia tejido 032','LAB-2025-0415','2025-05-06',3,'Normal','Formol','Muestra en buen estado.',0,2),
                            ('Muestra saliva 077','LAB-2025-0414','2025-05-06',4,'Normal','Reactivo A','Sin incidencias.',0,3.5);");
                    }
                }
            }
        }

        // Añade VolumenMl si la base de datos ya existía sin ese campo
        private static void AsegurarColumnaVolumen(SQLiteConnection conn)
        {
            bool existe = false;
            using (SQLiteCommand cmd = new SQLiteCommand("PRAGMA table_info(Muestras)", conn))
            using (SQLiteDataReader rd = cmd.ExecuteReader())
            {
                while (rd.Read())
                {
                    if (rd["name"].ToString() == "VolumenMl")
                    {
                        existe = true;
                        break;
                    }
                }
            }

            if (!existe)
            {
                Ejecutar(conn, "ALTER TABLE Muestras ADD COLUMN VolumenMl REAL NOT NULL DEFAULT 0");
            }

            Ejecutar(conn, "UPDATE Muestras SET VolumenMl = 5 WHERE VolumenMl = 0");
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