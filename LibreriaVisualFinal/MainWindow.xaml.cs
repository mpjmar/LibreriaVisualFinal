using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace LibreriaVisualFinal
{
    public partial class MainWindow : Window
    {
        private List<Muestra> todas = new List<Muestra>();
        private Muestra seleccionada = null;
        private TipoMuestra tipoSeleccionado = null;

        public MainWindow()
        {
            InitializeComponent();
            btnAccion.Click += BtnAccion_Click;
            Database.Initialize();
            CargarTipos();
            CargarComboTipos();
            CargarMuestras();
        }

        private void BtnAccion_Click(object sender, RoutedEventArgs e)
        {
            miVisor.MensajeAccion = "Acción lanzada a las " + DateTime.Now.ToString("HH:mm:ss");

            Random random = new Random();
            miVisor.ProgresoValor = random.Next(0, 101);
        }

        // Carga el listado izquierdo con los tipos de muestra y su contador
        private void CargarTipos()
        {
            int idSeleccionadoAntes = 0;
            if (lstTipos.SelectedItem is TipoMuestra tipoActual)
                idSeleccionadoAntes = tipoActual.Id;

            var tipos = new List<TipoMuestra>();

            using (SQLiteConnection conn = Database.GetConnection())
            {
                conn.Open();

                int total = 0;
                using (SQLiteCommand cmd = new SQLiteCommand("SELECT COUNT(*) FROM Muestras", conn))
                {
                    total = Convert.ToInt32(cmd.ExecuteScalar());
                }
                tipos.Add(new TipoMuestra { Id = 0, Nombre = "Todas las muestras", Area = "Vista general", Cantidad = total });

                string sql = @"SELECT t.Id, t.Nombre, t.Area, COUNT(m.Id) AS Cantidad
                               FROM TiposMuestra t
                               LEFT JOIN Muestras m ON m.TipoId = t.Id
                               GROUP BY t.Id, t.Nombre, t.Area
                               ORDER BY t.Id";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                using (SQLiteDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        tipos.Add(new TipoMuestra
                        {
                            Id = Convert.ToInt32(rd["Id"]),
                            Nombre = rd["Nombre"].ToString(),
                            Area = rd["Area"].ToString(),
                            Cantidad = Convert.ToInt32(rd["Cantidad"])
                        });
                    }
                }
            }

            lstTipos.ItemsSource = tipos;

            // Restaurar selección anterior (o "Todas")
            TipoMuestra seleccionadoTipo = tipos.FirstOrDefault(t => t.Id == idSeleccionadoAntes);
            lstTipos.SelectedItem = seleccionadoTipo ?? tipos[0];
        }

        // Carga el ComboBox de tipos del formulario
        private void CargarComboTipos()
        {
            var tipos = new List<TipoMuestra>();
            using (SQLiteConnection conn = Database.GetConnection())
            {
                conn.Open();
                using (SQLiteCommand cmd = new SQLiteCommand("SELECT Id, Nombre, Area FROM TiposMuestra ORDER BY Id", conn))
                using (SQLiteDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        tipos.Add(new TipoMuestra
                        {
                            Id = Convert.ToInt32(rd["Id"]),
                            Nombre = rd["Nombre"].ToString(),
                            Area = rd["Area"].ToString()
                        });
                    }
                }
            }
            cmbTipo.ItemsSource = tipos;
        }

        // Carga el listado central, filtrando por tipo y/o texto de búsqueda
        private void CargarMuestras(int? tipoId = null, string filtro = "")
        {
            todas = new List<Muestra>();

            using (SQLiteConnection conn = Database.GetConnection())
            {
                conn.Open();

                string sql = @"SELECT m.Id, m.Nombre, m.Codigo, m.FechaRecepcion, m.TipoId,
                                      t.Nombre AS TipoNombre, m.Resultado, m.Reactivos,
                                      m.Observaciones, m.Urgente, m.VolumenMl
                               FROM Muestras m
                               JOIN TiposMuestra t ON m.TipoId = t.Id
                               WHERE (@tipoId IS NULL OR m.TipoId = @tipoId)
                                 AND (@f = '' OR m.Nombre LIKE @f OR m.Codigo LIKE @f OR t.Nombre LIKE @f)
                               ORDER BY m.FechaRecepcion DESC, m.Id DESC";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@tipoId", (object)tipoId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@f", string.IsNullOrWhiteSpace(filtro) ? "" : "%" + filtro + "%");

                    using (SQLiteDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            todas.Add(new Muestra
                            {
                                Id = Convert.ToInt32(rd["Id"]),
                                Nombre = rd["Nombre"].ToString(),
                                Codigo = rd["Codigo"].ToString(),
                                FechaRecepcion = rd["FechaRecepcion"].ToString(),
                                TipoId = Convert.ToInt32(rd["TipoId"]),
                                TipoNombre = rd["TipoNombre"].ToString(),
                                Resultado = rd["Resultado"].ToString(),
                                Reactivos = rd["Reactivos"] == DBNull.Value ? "" : rd["Reactivos"].ToString(),
                                Observaciones = rd["Observaciones"] == DBNull.Value ? "" : rd["Observaciones"].ToString(),
                                Urgente = Convert.ToInt32(rd["Urgente"]) == 1,
                                VolumenMl = rd["VolumenMl"] == DBNull.Value ? 0 : Convert.ToDouble(rd["VolumenMl"])
                            });
                        }
                    }
                }
            }

            lstMuestras.ItemsSource = null;
            lstMuestras.ItemsSource = todas;
            txtContador.Text = todas.Count + " registros";
        }

        private int? TipoSeleccionadoId()
        {
            TipoMuestra tipo = lstTipos.SelectedItem as TipoMuestra;
            if (tipo == null || tipo.Id == 0) return null;
            return tipo.Id;
        }

        private void lstTipos_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded) return;
            TipoMuestra tipo = lstTipos.SelectedItem as TipoMuestra;
            txtFiltroTipo.Text = tipo == null || tipo.Id == 0 ? "Todos los tipos" : tipo.Nombre;
            MostrarTipoSeleccionado(tipo);
            CargarMuestras(TipoSeleccionadoId(), txtBuscar.Text);
        }

        // Rellena el formulario del tipo o lo deja vacío si está "Todas"
        private void MostrarTipoSeleccionado(TipoMuestra tipo)
        {
            if (tipo == null || tipo.Id == 0)
            {
                tipoSeleccionado = null;
                txtTipoNombre.Text = "";
                txtTipoArea.Text = "";
                txtTituloTipo.Text = "NUEVO TIPO";
                return;
            }

            tipoSeleccionado = tipo;
            txtTipoNombre.Text = tipo.Nombre;
            txtTipoArea.Text = tipo.Area;
            txtTituloTipo.Text = "EDITAR TIPO";
        }

        private void btnNuevoTipo_Click(object sender, RoutedEventArgs e)
        {
            lstTipos.SelectedItem = null;
            tipoSeleccionado = null;
            txtTipoNombre.Text = "";
            txtTipoArea.Text = "";
            txtTituloTipo.Text = "NUEVO TIPO";
            txtTipoNombre.Focus();
        }

        // Inserta o actualiza un tipo de muestra
        private void btnGuardarTipo_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTipoNombre.Text) ||
                string.IsNullOrWhiteSpace(txtTipoArea.Text))
            {
                MessageBox.Show("Completa el nombre y el área del tipo.", "Aviso",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (SQLiteConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    string sql;
                    if (tipoSeleccionado == null)
                    {
                        sql = "INSERT INTO TiposMuestra (Nombre, Area) VALUES (@Nombre, @Area)";
                    }
                    else
                    {
                        sql = "UPDATE TiposMuestra SET Nombre=@Nombre, Area=@Area WHERE Id=@Id";
                    }

                    using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Nombre", txtTipoNombre.Text.Trim());
                        cmd.Parameters.AddWithValue("@Area", txtTipoArea.Text.Trim());
                        if (tipoSeleccionado != null)
                            cmd.Parameters.AddWithValue("@Id", tipoSeleccionado.Id);

                        cmd.ExecuteNonQuery();
                    }
                }

                string nombreGuardado = txtTipoNombre.Text.Trim();
                string areaGuardada = txtTipoArea.Text.Trim();
                CargarTipos();
                CargarComboTipos();

                TipoMuestra guardado = (lstTipos.ItemsSource as List<TipoMuestra>)
                    .FirstOrDefault(t => t.Id != 0 && t.Nombre == nombreGuardado && t.Area == areaGuardada);
                if (guardado != null)
                    lstTipos.SelectedItem = guardado;

                MessageBox.Show("Tipo de muestra guardado correctamente.", "OK",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show("Error al guardar el tipo: " + ex.Message, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Elimina un tipo solo si no tiene muestras asociadas
        private void btnEliminarTipo_Click(object sender, RoutedEventArgs e)
        {
            if (tipoSeleccionado == null)
            {
                MessageBox.Show("Selecciona un tipo de muestra para eliminar.", "Aviso",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (tipoSeleccionado.Cantidad > 0)
            {
                MessageBox.Show("No se puede eliminar un tipo que tiene muestras asociadas.", "Aviso",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBoxResult r = MessageBox.Show(
                "¿Eliminar el tipo " + tipoSeleccionado.Nombre + "?",
                "Confirmar eliminación",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (r != MessageBoxResult.Yes) return;

            using (SQLiteConnection conn = Database.GetConnection())
            {
                conn.Open();
                using (SQLiteCommand cmd = new SQLiteCommand("DELETE FROM TiposMuestra WHERE Id=@Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", tipoSeleccionado.Id);
                    cmd.ExecuteNonQuery();
                }
            }

            tipoSeleccionado = null;
            CargarTipos();
            CargarComboTipos();
            CargarMuestras();

            MessageBox.Show("Tipo de muestra eliminado.", "OK",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void txtBuscar_TextChanged(object sender, TextChangedEventArgs e)
        {
            txtPlaceholderBuscar.Visibility = string.IsNullOrEmpty(txtBuscar.Text)
                ? Visibility.Visible
                : Visibility.Collapsed;

            if (!IsLoaded) return;
            CargarMuestras(TipoSeleccionadoId(), txtBuscar.Text);
        }

        private void lstMuestras_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            seleccionada = lstMuestras.SelectedItem as Muestra;
            if (seleccionada == null) return;
            RellenarFormulario(seleccionada);
        }

        // Rellena el formulario con los datos de la muestra seleccionada
        private void RellenarFormulario(Muestra m)
        {
            txtTituloRegistro.Text = m.Codigo;
            txtNombre.Text = m.Nombre;
            txtCodigo.Text = m.Codigo;

            if (DateTime.TryParse(m.FechaRecepcion, out DateTime fecha))
                dpFecha.SelectedDate = fecha;
            else
                dpFecha.SelectedDate = null;

            cmbTipo.SelectedValue = m.TipoId;

            rbNormal.IsChecked = m.Resultado == "Normal";
            rbRevision.IsChecked = m.Resultado == "En revisión";
            rbCritico.IsChecked = m.Resultado == "Crítico";

            var reactivos = (m.Reactivos ?? "")
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(r => r.Trim()).ToList();
            chkEDTA.IsChecked = reactivos.Contains("EDTA");
            chkReactivoA.IsChecked = reactivos.Contains("Reactivo A");
            chkTira.IsChecked = reactivos.Contains("Tira reactiva");
            chkFormol.IsChecked = reactivos.Contains("Formol");

            txtObservaciones.Text = m.Observaciones;
            chkUrgente.IsChecked = m.Urgente;
            txtVolumen.Text = m.VolumenMl > 0
                ? m.VolumenMl.ToString("0.##", CultureInfo.CurrentCulture)
                : "";
        }

        // Limpia el formulario para crear una muestra nueva
        private void LimpiarFormulario()
        {
            seleccionada = null;
            lstMuestras.SelectedItem = null;
            txtTituloRegistro.Text = "Nueva muestra";
            txtNombre.Text = "";
            txtCodigo.Text = "";
            dpFecha.SelectedDate = null;
            cmbTipo.SelectedIndex = -1;
            rbNormal.IsChecked = true;
            rbRevision.IsChecked = false;
            rbCritico.IsChecked = false;
            chkEDTA.IsChecked = false;
            chkReactivoA.IsChecked = false;
            chkTira.IsChecked = false;
            chkFormol.IsChecked = false;
            txtObservaciones.Text = "";
            chkUrgente.IsChecked = false;
            txtVolumen.Text = "";
        }

        private void btnNueva_Click(object sender, RoutedEventArgs e)
        {
            LimpiarFormulario();
            txtNombre.Focus();
        }

        private void btnLimpiar_Click(object sender, RoutedEventArgs e)
        {
            LimpiarFormulario();
        }

        // Devuelve el resultado seleccionado en los RadioButton
        private string ObtenerResultado()
        {
            if (rbCritico.IsChecked == true) return "Crítico";
            if (rbRevision.IsChecked == true) return "En revisión";
            return "Normal";
        }

        // Valida el volumen: admite coma o punto decimal
        private bool TryObtenerVolumen(out double volumen)
        {
            string texto = txtVolumen.Text.Trim().Replace(',', '.');
            return double.TryParse(texto, NumberStyles.Any, CultureInfo.InvariantCulture, out volumen)
                   && volumen > 0;
        }

        // Devuelve los reactivos marcados como texto separado por comas
        private string ObtenerReactivos()
        {
            var lista = new List<string>();
            if (chkEDTA.IsChecked == true) lista.Add("EDTA");
            if (chkReactivoA.IsChecked == true) lista.Add("Reactivo A");
            if (chkTira.IsChecked == true) lista.Add("Tira reactiva");
            if (chkFormol.IsChecked == true) lista.Add("Formol");
            return string.Join(",", lista);
        }

        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            // Validación mínima: campos obligatorios
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtCodigo.Text) ||
                dpFecha.SelectedDate == null ||
                cmbTipo.SelectedValue == null)
            {
                MessageBox.Show("Completa los campos obligatorios (*).", "Aviso",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // El volumen es opcional: vacío se guarda como 0
            double volumenMl = 0;
            if (!string.IsNullOrWhiteSpace(txtVolumen.Text) &&
                !TryObtenerVolumen(out volumenMl))
            {
                MessageBox.Show("El volumen debe ser un número mayor que 0.", "Aviso",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (SQLiteConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    string sql;
                    if (seleccionada == null)
                    {
                        // Insertar nueva muestra
                        sql = @"INSERT INTO Muestras
                                (Nombre,Codigo,FechaRecepcion,TipoId,Resultado,Reactivos,Observaciones,Urgente,VolumenMl)
                                VALUES (@Nombre,@Codigo,@Fecha,@TipoId,@Resultado,@Reactivos,@Obs,@Urgente,@VolumenMl)";
                    }
                    else
                    {
                        // Actualizar muestra existente
                        sql = @"UPDATE Muestras SET
                                Nombre=@Nombre, Codigo=@Codigo, FechaRecepcion=@Fecha, TipoId=@TipoId,
                                Resultado=@Resultado, Reactivos=@Reactivos, Observaciones=@Obs, Urgente=@Urgente,
                                VolumenMl=@VolumenMl
                                WHERE Id=@Id";
                    }

                    using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text.Trim());
                        cmd.Parameters.AddWithValue("@Codigo", txtCodigo.Text.Trim());
                        cmd.Parameters.AddWithValue("@Fecha", dpFecha.SelectedDate.Value.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@TipoId", Convert.ToInt32(cmbTipo.SelectedValue));
                        cmd.Parameters.AddWithValue("@Resultado", ObtenerResultado());
                        cmd.Parameters.AddWithValue("@Reactivos", ObtenerReactivos());
                        cmd.Parameters.AddWithValue("@Obs", txtObservaciones.Text.Trim());
                        cmd.Parameters.AddWithValue("@Urgente", chkUrgente.IsChecked == true ? 1 : 0);
                        cmd.Parameters.AddWithValue("@VolumenMl", volumenMl);
                        if (seleccionada != null)
                            cmd.Parameters.AddWithValue("@Id", seleccionada.Id);

                        cmd.ExecuteNonQuery();
                    }
                }

                string codigoGuardado = txtCodigo.Text.Trim();
                CargarTipos();
                CargarComboTipos();
                CargarMuestras(TipoSeleccionadoId(), txtBuscar.Text);

                // Reseleccionar la muestra guardada
                Muestra guardada = todas.FirstOrDefault(m => m.Codigo == codigoGuardado);
                if (guardada != null)
                {
                    lstMuestras.SelectedItem = guardada;
                    RellenarFormulario(guardada);
                }

                MessageBox.Show("Muestra guardada correctamente.", "OK",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnEliminar_Click(object sender, RoutedEventArgs e)
        {
            if (seleccionada == null)
            {
                MessageBox.Show("Selecciona una muestra para eliminar.", "Aviso",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBoxResult r = MessageBox.Show(
                "¿Eliminar la muestra " + seleccionada.Codigo + "?",
                "Confirmar eliminación",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (r != MessageBoxResult.Yes) return;

            using (SQLiteConnection conn = Database.GetConnection())
            {
                conn.Open();
                // Eliminar muestra por Id (consulta con parámetro)
                using (SQLiteCommand cmd = new SQLiteCommand("DELETE FROM Muestras WHERE Id=@Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", seleccionada.Id);
                    cmd.ExecuteNonQuery();
                }
            }

            CargarTipos();
            CargarMuestras(TipoSeleccionadoId(), txtBuscar.Text);
            LimpiarFormulario();

            MessageBox.Show("Muestra eliminada.", "OK",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}