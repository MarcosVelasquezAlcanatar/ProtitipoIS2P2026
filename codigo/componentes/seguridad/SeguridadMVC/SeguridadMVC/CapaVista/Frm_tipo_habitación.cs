using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Capa_Vista_Seguridad
{
    public partial class Frm_tipo_habitación : Form
    {
        public Frm_tipo_habitación()
        {
            InitializeComponent();





            Capa_Controlador_Navegador.Cls_ConfiguracionDataGridView config = new Capa_Controlador_Navegador.Cls_ConfiguracionDataGridView
            {
                Ancho = 1100,
                Alto = 200,
                PosX = 10,
                PosY = 300,
                ColorFondo = Color.AliceBlue,
                TipoScrollBars = ScrollBars.Both,
                Nombre = "dgv_tipo_habitacion"
            };



            string[] columnas = {
                    "tipoHabitacion",
                    "idTipoHabitacion",
                    "nombre",
                    "estatus",
                   

                };

            string[] sEtiquetas = {
                    "Código Tipo Habitación",
                    "Nombre",
                    "Estatus",
                    
                };
            int id_aplicacion = 703;
            int id_Modulo = 44;
            navegador1.IPkId_Aplicacion = id_aplicacion;
            navegador1.IPkId_Modulo = id_Modulo;
            navegador1.configurarDataGridView(config);
            navegador1.SNombreTabla = columnas[0];
            navegador1.SAlias = columnas;
            navegador1.SEtiquetas = sEtiquetas;
            navegador1.mostrarDatos();






        }
    }
}
