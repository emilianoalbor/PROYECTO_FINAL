/*
 * Creado por SharpDevelop.
 * Usuario: CC2_PC02
 * Fecha: 08/12/2026
 * Hora: 08:06 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace FINALPROYECTO
{
	/// <summary>
	/// Description of Form1.
	/// </summary>
	public partial class Form1 : Form
	{
		public Form1()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
			this.IsMdiContainer = true;
            this.WindowState = FormWindowState.Maximized;
		}
		
		
		void ToolStripButton1Click(object sender, EventArgs e)
		{
			MainForm f = new MainForm();
             f.Show();
             this.Close();
		}
		
		void ToolStripButton2Click(object sender, EventArgs e)
		{
			ACERCA_DE f = new ACERCA_DE();
			f.Show();
			this.Close();
		}
		
		void ToolStripButton3Click(object sender, EventArgs e)
		{
			MainForm f = new MainForm();
             f.Show();
             this.Close();
		}
		
		void ToolStripButton4Click(object sender, EventArgs e)
		{
			  DialogResult respuesta = MessageBox.Show(
         "¿Estás seguro de que deseas salir de la aplicación?",
         "Confirmar salida",
         MessageBoxButtons.YesNo,
         MessageBoxIcon.Question
         );
         if (respuesta == DialogResult.Yes)
         {
           Application.Exit();
         }
         
         }
	}
}

