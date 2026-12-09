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
using System.Drawing;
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
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void Button1Click(object sender, EventArgs e)
		{
			if(textBox1.Text == "CBTIS217" || textBox2.Text == "1234")
			{
				MessageBox.Show("bienvenid@ 😁😁😁");
				Form1 t = new Form1();
				t.Show();
				this.Hide();
			}
			else 
			{
				MessageBox.Show("LO SIENTO, CONTRACEÑA O USUARIO INCORRECTO 😭😭😭");
			}
		}
	}
}
