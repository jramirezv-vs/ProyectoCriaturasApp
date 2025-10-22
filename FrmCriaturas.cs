using ProyectoCriaturasApp.Entidades;
using ProyectoCriaturasApp.Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoCriaturasApp
{
    public partial class FrmCriaturas : Form
    {
        private LNCriaturas lnCriaturas = new LNCriaturas();
        public FrmCriaturas()
        {
            InitializeComponent();
        }

        private void FrmCriaturas_Load(object sender, EventArgs e)
        {
            grdCriaturas.DataSource = lnCriaturas.Listar();
        }

        private void btnCrearCriaturas_Click(object sender, EventArgs e)
        {
            try
            {
                Criaturas criatura = new Criaturas();
                criatura.IdCriatura = new Random().Next();
                criatura.Resistencia = new Random().Next(1,100);
                criatura.Costo = new Random().Next(1,1000);
                criatura.Poder = new Random().Next(1,100);
                criatura.Nivel = new Random().Next(1, 5);
                criatura.Tipo = "Agua";
                criatura.Nombre = String.Format("Criatura {0}", new Random().Next());

                lnCriaturas.Crear(criatura);
            }
            catch (Exception)
            {

                MessageBox.Show("Los datos ingresados son incorrectos", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            
        }
    }
}
