/*
 * Creado por SharpDevelop.
 * Usuario: CC1_PC22
 * Fecha: 09/12/2026
 * Hora: 09:12 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace FINALPROYECTO
{
	/// <summary>
	/// Description of ACERCA_DE.
	/// </summary>
	public partial class ACERCA_DE : Form
	{
		public ACERCA_DE()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void ACERCA_DELoad(object sender, EventArgs e)
		{
			
		}
		
		void Button1Click(object sender, EventArgs e)
		{
			Form1 f = new Form1();
             f.Show();
             this.Close();
		}
	}
}
