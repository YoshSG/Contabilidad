using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BalanceGeneral
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form3 balancegeneral = new Form3();
            balancegeneral.label1.Text = this.Empresa.Text + " " + "SA de CV";
            balancegeneral.label2.Text = "BALANCE GENERAL DEL " + this.Periodo.Text;

            balancegeneral.label4.Text =
                            $"{ "CAJA:".PadRight(20) } {Convert.ToInt32(this.caja.Text),21:C0}\n" +
                            $"{ "BANCOS:".PadRight(20) } {Convert.ToInt32(this.banco.Text),17:C0}\n" +
                            $"{ "CLIENTES:".PadRight(20) } {Convert.ToInt32(this.clientes.Text),17:C0}\n" +
                            $"{ "DEUDORES:".PadRight(20) } {Convert.ToInt32(this.deudores.Text),14:C0}\n" +
                            $"{ "ALMACEN:".PadRight(20) } {Convert.ToInt32(this.almacen.Text),16:C0}";

            int CAJA, BANCOS, CLIENTES, DEUDORES, ALMACEN, SUMAAC;
            CAJA = Convert.ToInt32(caja.Text);
            BANCOS = Convert.ToInt32(banco.Text);
            CLIENTES = Convert.ToInt32(clientes.Text);
            DEUDORES = Convert.ToInt32(deudores.Text);
            ALMACEN = Convert.ToInt32(almacen.Text);

            SUMAAC = CAJA + BANCOS + CLIENTES + DEUDORES + ALMACEN;
            balancegeneral.label6.Text = "$" + Convert.ToString(SUMAAC);

            balancegeneral.label8.Text =
                $"{ "TERRENO:".PadRight(20) } {Convert.ToInt32(this.terreno.Text),24:C0}\n" +
                $"{ "EDIFICIO:".PadRight(20) } {Convert.ToInt32(this.edificio.Text),27:C0}\n" +
                $"{ "MAQUINARIA Y EQUIPO:".PadRight(20) } {Convert.ToInt32(this.MAQyEQ.Text),13:C0}\n" +
                $"{ "MOBILIARIO Y EQUIPO:".PadRight(20) } {Convert.ToInt32(this.MOByEQ.Text),15:C0}\n" +
                $"{ "EQUIPO DE COMPUTO:".PadRight(20) } {Convert.ToInt32(this.EQdeCOM.Text),13:C0}\n" +
                $"{ "EQUIPO DE TRANSPORTE:".PadRight(20) } {Convert.ToInt32(this.EQdeTRANS.Text),8:C0}\n" +
                $"{ "GASTOS DE ORGANIZACION:".PadRight(20) } {Convert.ToInt32(this.GTSdeORG.Text),4:C0}\n" +
                $"{ "GASTOS DE INSTALACION:".PadRight(20) } {Convert.ToInt32(this.GTSdeINS.Text),7:C0}\n" +
                $"{ "SEGUROS PAG x ANT:".PadRight(20) } {Convert.ToInt32(this.SEGxANT.Text),14:C0}\n" +
                $"{ "PROPAGANDA Y PUBLICIDAD:".PadRight(20) } {Convert.ToInt32(this.PROPyPUB.Text),2:C0}\n" +
                $"{ "PAP Y ART OFICINA:".PadRight(20) } {Convert.ToInt32(this.PAPyART.Text),16:C0}";

            int TERRENO, EDIFICIO, MAQYEQ, MOBYEQ, EQDECOM, EQDETRANS, GTSDEORG, GTSDEINS, SEGXANT, PROPYPUB, PAPYART, SUMANC;
            TERRENO = Convert.ToInt32(terreno.Text);
            EDIFICIO = Convert.ToInt32(edificio.Text);
            MAQYEQ = Convert.ToInt32(MAQyEQ.Text);
            MOBYEQ = Convert.ToInt32(MOByEQ.Text);
            EQDECOM = Convert.ToInt32(EQdeCOM.Text);
            EQDETRANS = Convert.ToInt32(EQdeTRANS.Text);
            GTSDEORG = Convert.ToInt32(GTSdeORG.Text);
            GTSDEINS = Convert.ToInt32(GTSdeINS.Text);
            SEGXANT = Convert.ToInt32(SEGxANT.Text);
            PROPYPUB = Convert.ToInt32(PROPyPUB.Text);
            PAPYART = Convert.ToInt32(PAPyART.Text);

            SUMANC = TERRENO + EDIFICIO + MAQYEQ + MOBYEQ + EQDECOM + EQDETRANS + GTSDEORG + GTSDEINS + SEGXANT + PROPYPUB + PAPYART;
            balancegeneral.label11.Text = "$" + Convert.ToString(SUMANC);

            int SUMATA;
            SUMATA = SUMAAC + SUMANC;
            balancegeneral.label12.Text = "$" + Convert.ToString(SUMATA);

            balancegeneral.label16.Text =
                $"{ "PROVEEDORES:".PadRight(20) } {Convert.ToInt32(this.proveedores.Text),10:C0}\n" +
                $"{ "ACREEDORES:".PadRight(20) } {Convert.ToInt32(this.acreedores.Text),10:C0}\n" +
                $"{ "DOC X PAGAR:".PadRight(20) } {Convert.ToInt32(this.DOCyPAG.Text),10:C0}\n" +
                $"{ "IMP X PAGAR:".PadRight(20) } {Convert.ToInt32(this.IMPyPAG.Text),10:C0}";

            int PROVEEDORES, ACREEDORES, DOCXPAG, IMPXPAG, SUMAPCP;
            PROVEEDORES = Convert.ToInt32(proveedores.Text);
            ACREEDORES = Convert.ToInt32(acreedores.Text);
            DOCXPAG = Convert.ToInt32(DOCyPAG.Text);
            IMPXPAG = Convert.ToInt32(IMPyPAG.Text);

            SUMAPCP = PROVEEDORES + ACREEDORES + DOCXPAG + IMPXPAG;
            balancegeneral.label18.Text = "$" + Convert.ToString(SUMAPCP);

            balancegeneral.label20.Text = 
                $"{ "ACR HIP:".PadRight(20) } {Convert.ToInt32(this.ACREEDHIP.Text),12:C0}";

            int ACRHIP, SUMAPLP, SUMATP;
            ACRHIP= Convert.ToInt32(ACREEDHIP.Text);

            SUMAPLP = ACRHIP;
            balancegeneral.label22.Text = "$" + Convert.ToString(SUMAPLP);

            SUMATP = SUMAPCP + SUMAPLP;
            balancegeneral.label24.Text = "$" + Convert.ToString(SUMATP);

            balancegeneral.label26.Text = 
                $"{ "CAPITAL SOCIAL:".PadRight(20) } {Convert.ToInt32(this.CAPSOCIAL.Text),10:C0}\n" +
                $"{ "UTILIDAD DEL EJ:".PadRight(20) } {Convert.ToInt32(this.utilidad.Text),10:C0}";

            int CSOCIAL, UTDELEJE, SUMACC, SUMAPASCAP;
            CSOCIAL= Convert.ToInt32(CAPSOCIAL.Text);
            UTDELEJE = Convert.ToInt32(utilidad.Text);

            SUMACC = CSOCIAL + UTDELEJE;
            balancegeneral.label28.Text = "$" + Convert.ToString(SUMACC);

            SUMAPASCAP = SUMATP + SUMACC;
            balancegeneral.label30.Text = "$" + Convert.ToString(SUMAPASCAP);

            balancegeneral.label14.Text = this.elaboracion.Text;
            balancegeneral.label32.Text = this.autorizacion.Text;

            balancegeneral.Show();
            this.Hide();
        }

        private void Empresa_TextChanged(object sender, EventArgs e)
        {

        }

        private void Empresa_KeyPress(object sender, KeyPressEventArgs e)
        {

        }
    }
}
