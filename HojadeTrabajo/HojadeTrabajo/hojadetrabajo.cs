using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace HojadeTrabajo
{
    public partial class HDT : Form
    {
        private Button btnLimpiar;
        private bool allowEdit = true;

        public HDT()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.Sizable;

            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView1.CellValueChanged += dataGridView1_CellValueChanged;
            dataGridView1.EditingControlShowing += dataGridView1_EditingControlShowing;

            btnLimpiar = new Button();
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.Dock = DockStyle.Bottom;
            btnLimpiar.Height = 30;
            btnLimpiar.Click += BtnLimpiar_Click;
            this.Controls.Add(btnLimpiar);
        }

        private void HDT_Load(object sender, EventArgs e)
        {
            dataGridView1.ColumnCount = 11;
            dataGridView1.Columns[0].Name = "Concepto";
            dataGridView1.Columns[1].Name = "Saldos Iniciales - Cargo";
            dataGridView1.Columns[2].Name = "Saldos Iniciales - Abono";
            dataGridView1.Columns[3].Name = "Movimientos - Cargo";
            dataGridView1.Columns[4].Name = "Movimientos - Abono";
            dataGridView1.Columns[5].Name = "Ajustes - Cargo";
            dataGridView1.Columns[6].Name = "Ajustes - Abono";
            dataGridView1.Columns[7].Name = "Reclasificacion - Cargo";
            dataGridView1.Columns[8].Name = "Reclasificacion - Abono";
            dataGridView1.Columns[9].Name = "Saldos Finales - Cargo";
            dataGridView1.Columns[10].Name = "Saldos Finales - Abono";

            string[][] filas = {
                new[] { "Bancos", "", "", "", "", "", "" },
                new[] { "Terreno", "", "", "", "", "", "" },
                new[] { "Edificio", "", "", "", "", "", "" },
                new[] { "Capital Social", "", "", "", "", "", "" },
                new[] { "Almacén", "", "", "", "", "", "" },
                new[] { "Clientes", "", "", "", "", "", "" },
                new[] { "Proveedores", "", "", "", "", "", "" },
                new[] { "Acreedores", "", "", "", "", "", "" },
                new[] { "Propaganda y Publicidad", "", "", "", "", "", "" },
                new[] { "Ventas", "", "", "", "", "", "" },
                new[] { "Costos de Ventas", "", "", "", "", "", "" },
                new[] { "Gastos de ventas", "", "", "", "", "", "" },
                new[] { "Gastos de Administración", "", "", "", "", "", "" },
                new[] { "Pérdidas y Ganancias", "", "", "", "", "", "" },
                new[] { "Utilidad del Ejercicio", "", "", "", "", "", "" },
                new[] { "SUMAS IGUALES", "", "", "", "", "", "" }
            };

            foreach (var fila in filas)
            {
                dataGridView1.Rows.Add(fila[0], fila[1], fila[2], fila[3], fila[4], fila[5], fila[6], "", "", "", "");
            }
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;
                for (int i = 1; i < dataGridView1.ColumnCount; i++)
                {
                    row.Cells[i].Value = "";
                }
            }
        }

        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (!allowEdit || e.RowIndex < 0 || e.ColumnIndex < 0) return;

            var row = dataGridView1.Rows[e.RowIndex];
            string concepto = row.Cells[0].Value?.ToString() ?? "";

            if (concepto == "SUMAS IGUALES") return;

            allowEdit = false;

            // Intercambio entre columnas 5 y 6 si es "Pérdidas y Ganancias"
            if (concepto == "Pérdidas y Ganancias" && (e.ColumnIndex == 5 || e.ColumnIndex == 6))
            {
                string valCargo = row.Cells[5].Value?.ToString() ?? "";
                string valAbono = row.Cells[6].Value?.ToString() ?? "";

                row.Cells[5].Value = valAbono;
                row.Cells[6].Value = valCargo;
            }

            // Si es cuenta de resultado, reflejar en Ajustes
            if (EsCuentaDeResultado(concepto))
            {
                if (e.ColumnIndex == 3) // Movimientos - Cargo
                {
                    row.Cells[6].Value = row.Cells[3].Value; // Ajustes - Abono
                }
                else if (e.ColumnIndex == 4) // Movimientos - Abono
                {
                    row.Cells[5].Value = row.Cells[4].Value; // Ajustes - Cargo
                }

                ActualizarPerdidasYGanancias();
            }

            allowEdit = true;

            RecalcularFila(e.RowIndex);
            ActualizarUtilidad();
            ValidarSumasIguales();
        }

        private void ActualizarPerdidasYGanancias()
        {
            double totalCargo = 0;
            double totalAbono = 0;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;
                string cuenta = row.Cells[0].Value?.ToString() ?? "";

                if (cuenta == "Ventas" || cuenta == "Costos de Ventas" ||
                    cuenta == "Gastos de ventas" || cuenta == "Gastos de Administración")
                {
                    totalCargo += ParseCell(row.Cells[6]); // Ajustes - Cargo
                    totalAbono += ParseCell(row.Cells[5]); // Ajustes - Abono
                }
            }

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;
                if ((row.Cells[0].Value?.ToString() ?? "") == "Pérdidas y Ganancias")
                {
                    allowEdit = false;

                    // Ajustes
                    row.Cells[5].Value = totalCargo > 0 ? totalCargo.ToString("N0") : "";
                    row.Cells[6].Value = totalAbono > 0 ? totalAbono.ToString("N0") : "";

                    // Reclasificación - Cargo: diferencia entre Ajustes - Cargo y Ajustes - Abono
                    double diferencia = totalCargo - totalAbono;
                    row.Cells[7].Value = diferencia != 0 ? Math.Abs(diferencia).ToString("N0") : "";

                    // Reclasificación - Abono vacío
                    row.Cells[8].Value = "";

                    allowEdit = true;
                    break;
                }
            }
        }

        private void RecalcularFila(int rowIndex)
        {
            var row = dataGridView1.Rows[rowIndex];

            double siCargo = ParseCell(row.Cells[1]);
            double siAbono = ParseCell(row.Cells[2]);
            double movCargo = ParseCell(row.Cells[3]);
            double movAbono = ParseCell(row.Cells[4]);
            double ajCargo = ParseCell(row.Cells[5]);
            double ajAbono = ParseCell(row.Cells[6]);

            double totalCargo = siCargo + movCargo + ajCargo;
            double totalAbono = siAbono + movAbono + ajAbono;

            double saldoFinalCargo = 0, saldoFinalAbono = 0;

            if (totalCargo > totalAbono)
                saldoFinalCargo = totalCargo - totalAbono;
            else if (totalAbono > totalCargo)
                saldoFinalAbono = totalAbono - totalCargo;

            allowEdit = false;
            row.Cells[9].Value = saldoFinalCargo > 0 ? saldoFinalCargo.ToString("N0") : "";
            row.Cells[10].Value = saldoFinalAbono > 0 ? saldoFinalAbono.ToString("N0") : "";
            allowEdit = true;
        }

        private void ActualizarUtilidad()
        {
            double totalIngresos = 0;
            double totalGastos = 0;
            double utilidad = 0;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;
                string cuenta = row.Cells[0].Value?.ToString() ?? "";

                if (cuenta == "Utilidad del Ejercicio" || cuenta == "SUMAS IGUALES" || cuenta == "Pérdidas y Ganancias") continue;

                if (EsCuentaDeResultado(cuenta))
                {
                    totalIngresos += ParseCell(row.Cells[8]); // Reclasificación - Abono
                    totalGastos += ParseCell(row.Cells[7]);   // Reclasificación - Cargo
                }
            }

            utilidad = totalIngresos - totalGastos;

            double perdidasGananciasReclasificacion = 0;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                string cuenta = row.Cells[0].Value?.ToString() ?? "";

                if (cuenta == "Pérdidas y Ganancias")
                {
                    perdidasGananciasReclasificacion = ParseCell(row.Cells[7]); // Reclasificación - Cargo
                    break;
                }
            }

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                string cuenta = row.Cells[0].Value?.ToString() ?? "";

                if (cuenta == "Utilidad del Ejercicio")
                {
                    allowEdit = false;

                    // Poner el valor de Pérdidas y Ganancias → Reclasificación Cargo en Utilidad del Ejercicio → Reclasificación Abono
                    row.Cells[8].Value = perdidasGananciasReclasificacion > 0 ? perdidasGananciasReclasificacion.ToString("N0") : "";

                    // También reflejar ese valor en Saldos Finales - Abono
                    row.Cells[10].Value = perdidasGananciasReclasificacion > 0 ? perdidasGananciasReclasificacion.ToString("N0") : "";

                    allowEdit = true;
                    break;
                }
            }
        }

        private void ValidarSumasIguales()
        {
            double[] sumas = new double[11]; // 11 columnas (0 a 10)

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;

                string cuenta = row.Cells[0].Value?.ToString() ?? "";
                if (cuenta == "SUMAS IGUALES") continue;

                for (int i = 1; i <= 10; i++) // columnas 1 a 10
                {
                    sumas[i] += ParseCell(row.Cells[i]);
                }
            }

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if ((row.Cells[0].Value?.ToString() ?? "") == "SUMAS IGUALES")
                {
                    allowEdit = false;

                    for (int i = 1; i <= 10; i++)
                    {
                        row.Cells[i].Value = sumas[i] > 0 ? sumas[i].ToString("N0") : "";
                    }

                    // Color si la suma de columnas 9 y 10 es igual
                    double totalCargoFinal = sumas[9];
                    double totalAbonoFinal = sumas[10];

                    row.DefaultCellStyle.BackColor =
                        Math.Abs(totalCargoFinal - totalAbonoFinal) < 0.01 ? Color.LightGreen : Color.LightCoral;

                    allowEdit = true;
                    break;
                }
            }
        }

        private bool EsCuentaDeResultado(string cuenta)
        {
            string[] cuentas = {
                "Ventas", "Costos de Ventas", "Gastos de ventas", "Gastos de Administración"
            };
            return cuentas.Contains(cuenta);
        }

        private double ParseCell(DataGridViewCell cell)
        {
            if (cell.Value == null) return 0;

            double result;
            double.TryParse(cell.Value.ToString(), out result);
            return result;
        }

        private void dataGridView1_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            e.Control.KeyPress -= Column_KeyPress;
            e.Control.KeyPress += Column_KeyPress;
        }

        private void Column_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void dataGridView1_CellValueChanged_1(object sender, DataGridViewCellEventArgs e) { }
        private void dataGridView1_EditingControlShowing_1(object sender, DataGridViewEditingControlShowingEventArgs e) { }
    }
}
