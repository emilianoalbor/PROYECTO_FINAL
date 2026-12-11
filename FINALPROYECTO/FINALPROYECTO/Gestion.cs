using System;
using System.Data;
using System.Windows.Forms;

namespace FINALPROYECTO
{
    public partial class Gestion : Form
    {
        private DataTable tabla = new DataTable();

        public Gestion()
        {
            InitializeComponent();

            // La tabla se crea aquí para que no dependa de una base de datos.
            tabla.Columns.Add("ID", typeof(int));
            tabla.Columns.Add("CODIGO", typeof(string));
            tabla.Columns.Add("NOMBRE", typeof(string));
            tabla.Columns.Add("CATEGORIA", typeof(string));
            tabla.Columns.Add("PRECIO", typeof(decimal));
            tabla.Columns.Add("STOCK", typeof(int));

            dataGridView1.DataSource = tabla;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            decimal precio;
            int stock;

            if (!decimal.TryParse(txtPrecio.Text, out precio))
            {
                MessageBox.Show("Escribe un precio válido.");
                txtPrecio.Focus();
                return;
            }

            if (!int.TryParse(txtStock.Text, out stock))
            {
                MessageBox.Show("Escribe un stock válido.");
                txtStock.Focus();
                return;
            }

            int nuevoId = 1;
            foreach (DataRow fila in tabla.Rows)
            {
                int id = Convert.ToInt32(fila["ID"]);
                if (id >= nuevoId)
                    nuevoId = id + 1;
            }

            tabla.Rows.Add(
                nuevoId,
                txtCodigo.Text.Trim(),
                txtNombre.Text.Trim(),
                txtCategoria.Text.Trim(),
                precio,
                stock
            );

            LimpiarCampos();
             txtCodigo.Focus();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string buscar = txtBuscar.Text.Trim();

            if (buscar == "")
            {
                dataGridView1.DataSource = tabla;
                return;
            }

            DataView vista = new DataView(tabla);
            vista.RowFilter =
                "Convert(ID, 'System.String') LIKE '%" + buscar + "%' OR " +
                "CODIGO LIKE '%" + buscar.Replace("'", "''") + "%' OR " +
                "NOMBRE LIKE '%" + buscar.Replace("'", "''") + "%' OR " +
                "CATEGORIA LIKE '%" + buscar.Replace("'", "''") + "%'";

            dataGridView1.DataSource = vista;
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
           if (dataGridView1.CurrentRow == null ||
                dataGridView1.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Selecciona un producto para actualizar.");
                return;
            }

            decimal precio;
            int stock;

            if (!decimal.TryParse(txtPrecio.Text, out precio))
            {
                MessageBox.Show("Escribe un precio válido.");
                txtPrecio.Focus();
                return;
            }

            if (!int.TryParse(txtStock.Text, out stock))
            {
                MessageBox.Show("Escribe un stock válido.");
                txtStock.Focus();
                return;
            }

            DataRowView filaVista =
                dataGridView1.CurrentRow.DataBoundItem as DataRowView;

            if (filaVista != null)
            {
                filaVista["CODIGO"] = txtCodigo.Text.Trim();
                filaVista["NOMBRE"] = txtNombre.Text.Trim();
                filaVista["CATEGORIA"] = txtCategoria.Text.Trim();
                filaVista["PRECIO"] = precio;
                filaVista["STOCK"] = stock;
            }

            LimpiarCampos();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null ||
                dataGridView1.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Selecciona un producto para actualizar.");
                return;
            }

            decimal precio;
            int stock;

            if (!decimal.TryParse(txtPrecio.Text, out precio))
            {
                MessageBox.Show("Escribe un precio válido.");
                txtPrecio.Focus();
                return;
            }

            if (!int.TryParse(txtStock.Text, out stock))
            {
                MessageBox.Show("Escribe un stock válido.");
                txtStock.Focus();
                return;
            }

            DataRowView filaVista =
                dataGridView1.CurrentRow.DataBoundItem as DataRowView;

            if (filaVista != null)
            {
                filaVista["CODIGO"] = txtCodigo.Text.Trim();
                filaVista["NOMBRE"] = txtNombre.Text.Trim();
                filaVista["CATEGORIA"] = txtCategoria.Text.Trim();
                filaVista["PRECIO"] = precio;
                filaVista["STOCK"] = stock;
            }

            LimpiarCampos();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dataGridView1.Rows[e.RowIndex].IsNewRow)
                return;

            DataGridViewRow fila = dataGridView1.Rows[e.RowIndex];

            txtId.Text = Convert.ToString(fila.Cells["ID"].Value);
            txtCodigo.Text = Convert.ToString(fila.Cells["CODIGO"].Value);
            txtNombre.Text = Convert.ToString(fila.Cells["NOMBRE"].Value);
            txtCategoria.Text = Convert.ToString(fila.Cells["CATEGORIA"].Value);
            txtPrecio.Text = Convert.ToString(fila.Cells["PRECIO"].Value);
            txtStock.Text = Convert.ToString(fila.Cells["STOCK"].Value);
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtBuscar.Clear();
            dataGridView1.DataSource = tabla;
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            txtId.Clear();
            txtCodigo.Clear();
            txtNombre.Clear();
            txtCategoria.Clear();
            txtPrecio.Clear();
            txtStock.Clear();
            txtCodigo.Focus();
        }
		
		void BtnLimpiarClick(object sender, EventArgs e)
		{
			txtBuscar.Text="";
			txtCategoria.Text="";
			txtCodigo.Text="";
			txtId.Text="";
			txtNombre.Text="";
			txtPrecio.Text="";
			txtStock.Text="";
		}
		
		void BtnActualizarClick(object sender, EventArgs e)
		{
			if (dataGridView1.CurrentRow == null ||
                dataGridView1.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Selecciona un producto para actualizar.");
                return;
            }

            decimal precio;
            int stock;

            if (!decimal.TryParse(txtPrecio.Text, out precio))
            {
                MessageBox.Show("Escribe un precio válido.");
                txtPrecio.Focus();
                return;
            }

            if (!int.TryParse(txtStock.Text, out stock))
            {
                MessageBox.Show("Escribe un stock válido.");
                txtStock.Focus();
                return;
            }

            DataRowView filaVista =
                dataGridView1.CurrentRow.DataBoundItem as DataRowView;

            if (filaVista != null)
            {
                filaVista["CODIGO"] = txtCodigo.Text.Trim();
                filaVista["NOMBRE"] = txtNombre.Text.Trim();
                filaVista["CATEGORIA"] = txtCategoria.Text.Trim();
                filaVista["PRECIO"] = precio;
                filaVista["STOCK"] = stock;
            }

            LimpiarCampos();
		}
		
		void BtnEliminarClick(object sender, EventArgs e)
		{
			// 1. Verificar que haya al menos una fila seleccionada
if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.IsNewRow)
{
    MessageBox.Show("Por favor, selecciona un producto de la tabla para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    return;
}

// 2. Pedir confirmación antes de borrar
DialogResult respuesta = MessageBox.Show(
    "¿Estás seguro de que deseas eliminar este registro?", 
    "Confirmar eliminación", 
    MessageBoxButtons.YesNo, 
    MessageBoxIcon.Question
);

if (respuesta == DialogResult.Yes)
{
    // 3. Eliminar la fila del DataTable enlazado (o directo del DataGridView)
    DataRowView filaSeleccionada = dataGridView1.CurrentRow.DataBoundItem as DataRowView;

    if (filaSeleccionada != null)
    {
        filaSeleccionada.Row.Delete();
    }
    else
    {
        dataGridView1.Rows.Remove(dataGridView1.CurrentRow);
    }

    // 4. Limpiar los cuadros de texto por si tenían cargados esos datos
    txtId.Clear();
    txtCodigo.Clear();
    txtNombre.Clear();
    txtCategoria.Clear();
    txtPrecio.Clear();
    txtStock.Clear();

    MessageBox.Show("Registro eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
}

		}
		
		void BtnGuardarClick(object sender, EventArgs e)
		{
			// 1. Validar que los campos de texto no estén vacíos
		if (string.IsNullOrWhiteSpace(txtCodigo.Text) || 
		    string.IsNullOrWhiteSpace(txtNombre.Text) || 
		    string.IsNullOrWhiteSpace(txtCategoria.Text))
		{
		    MessageBox.Show("Por favor, llena Código, Nombre y Categoría.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
		    return;
		}
		
		// 2. Validar Precio y Stock
		decimal precio;
		int stock;
		
		if (!decimal.TryParse(txtPrecio.Text, out precio) || precio < 0)
		{
		    MessageBox.Show("Escribe un precio válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
		    txtPrecio.Focus();
		    return;
		}
		
		if (!int.TryParse(txtStock.Text, out stock) || stock < 0)
		{
		    MessageBox.Show("Escribe un stock válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
		    txtStock.Focus();
		    return;
		}
		
		// 3. Obtener el DataTable que está conectado al DataGridView
		DataTable dt = dataGridView1.DataSource as DataTable;
		
		if (dt != null)
		{
		    // Calcular el ID automático
		    int nuevoId = 1;
		    foreach (DataRow fila in dt.Rows)
		    {
		        if (fila[0] != DBNull.Value)
		        {
		            int idActual = Convert.ToInt32(fila[0]);
		            if (idActual >= nuevoId)
		            {
		                nuevoId = idActual + 1;
		            }
		        }
		    }
		
		    // Agregar la fila al DataTable (se reflejará solo en el DataGridView)
		    dt.Rows.Add(
		        nuevoId,
		        txtCodigo.Text.Trim(),
		        txtNombre.Text.Trim(),
		        txtCategoria.Text.Trim(),
		        precio,
		        stock
		    );
		}
		else
		{
		    MessageBox.Show("El DataSource no es un DataTable directo. Revisa cómo lo conectaste.");
		}
		
		// 4. Limpiar los cuadros de texto
		txtId.Clear();
		txtCodigo.Clear();
		txtNombre.Clear();
		txtCategoria.Clear();
		txtPrecio.Clear();
		txtStock.Clear();
		txtCodigo.Focus();

		}
		
		void Button1Click(object sender, EventArgs e)
		{
			Form1 t = new Form1();
			t.Show();
			this.Hide();
		}
		
		void DataGridView1CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
			
		}
    }
}