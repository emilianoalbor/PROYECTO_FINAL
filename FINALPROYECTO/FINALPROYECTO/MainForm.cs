/*
 * Created by SharpDevelop.
 * User: CC2_PC03
 * Date: 08/12/2026
 * Time: 08:00 a. m.
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace FINALPROYECTO
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();
			this.StartPosition = FormStartPosition.CenterScreen;
			textBox2.UseSystemPasswordChar = true;
		}
		
		void Button1Click(object sender, EventArgs e)
		{
			string usuario = textBox1.Text.Trim();
			string clave = textBox2.Text.Trim();
			if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(clave))
			{
				MessageBox.Show("POR FAVOR, INGRESE USUARIO Y CONTRASEÑA.", "Campos vacíos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				textBox1.Focus();
				return;
			}
			string rutaDb = Path.Combine(Application.StartupPath, "Usuarios.mdb");
			string cadena = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + rutaDb + ";Persist Security Info=False;";

			try
			{
				using (OleDbConnection conn = new OleDbConnection(cadena))
				{
					conn.Open();
					string sql = "SELECT COUNT(*) FROM Usuario WHERE Usuario = ? AND [Contraseña] = ?";
					
					using (OleDbCommand cmd = new OleDbCommand(sql, conn))
					{
						cmd.Parameters.Add("?", OleDbType.VarChar).Value = usuario;
						cmd.Parameters.Add("?", OleDbType.VarChar).Value = clave;

						int existe = Convert.ToInt32(cmd.ExecuteScalar());

						if (existe > 0)
						{
							MessageBox.Show("bienvenid@ 😁😁😁", "Acceso correcto", MessageBoxButtons.OK, MessageBoxIcon.Information);
							
							Form1 t = new Form1();
							t.FormClosed += (s, args) => Application.Exit();
							t.Show();
							this.Hide();
						}
						else 
						{
							MessageBox.Show("LO SIENTO, CONTRASEÑA O USUARIO INCORRECTO 😭😭😭", "Error de acceso", MessageBoxButtons.OK, MessageBoxIcon.Error);
							textBox2.Clear();
							textBox2.Focus();
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error al conectar con Usuarios.mdb:\n" + ex.Message, "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
	}
}
