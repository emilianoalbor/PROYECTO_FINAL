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
	}
}
