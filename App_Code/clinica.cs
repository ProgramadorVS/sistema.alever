using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;
using System.Data;

/// <summary>
/// Descripción breve de clinica
/// </summary>
public class clinica
{
	public clinica()
	{
		//
		// TODO: Agregar aquí la lógica del constructor
		//       
    }
    public Boolean regresaBoolean(string valor)
    {
        Boolean regresar = false;
        if (valor == "1")
        {
            regresar = true;
        }
        else
        {
            regresar = false;
        }
        return regresar;
    }
    public void controlcbl(CheckBoxList control, string result)
    {
        string[] checkedBox = result.Split('$'); ;

        int index = int.Parse(checkedBox[checkedBox.Length - 1]);

        if (control.Items[index].Selected == true && index == 0)
        {
            //value = cblprurito.Items[index].Value;

            for (int i = 1; i < control.Items.Count; i++)
            {
                control.Items[i].Selected = false;
            }
        }
        else
        {            
            bool bandera = false;
            for (int i = 1; i < control.Items.Count; i++)
            {
                if (control.Items[i].Selected == true)
                {
                    bandera = true;
                }
            }
            if (!bandera) { control.Items[0].Selected = true; } else { control.Items[0].Selected = false; }
        }
        //else
        //{
        //    if (control.Items[index].Selected)
        //    {
        //        control.Items[0].Selected = true;
        //        //control.Items[index].Selected = false;
        //    }
        //    else 
        //    {
        //        control.Items[0].Selected = false;
        //        control.Items[index].Selected = true;
                
        //    }
            
        //}
    }
    public void verificarcb(CheckBox control, TextBox texto)
    {
        if (control.Checked) { texto.ReadOnly = false; texto.Focus(); }
        else { texto.Text = ""; texto.ReadOnly = true; }
    }

    //Calcular Edad exacta!!!
    public string calcularEdad(string fechaactual,string fechanacimiento)
    {
        string regresafecha = "";
        string fecha = fechaactual;
        if (fecha.Length == 10 && fecha != "__/__/____")
        {
            string fechanaci = fechanacimiento;
            //DateTime fechan = Convert.ToDateTime(fechanaci);
            DateTime fechan = DateTime.ParseExact(fechanaci, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
            //DateTime fechac = Convert.ToDateTime(fecha);
            DateTime fechac = DateTime.ParseExact(fecha, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
            //int y = fechac.Year-fechan.Year;
            //int m = fechac.Month-fechan.Month;
            //int d = fechac.Day-fechan.Day;

            // Años mes y dia de la edad exacta
            int anoedad = 0;
            int mesedad = 0;
            int diaedad = 0;
            int dia = 31;
            int mes = 12;
            //regresafecha = Math.Abs(y) + "a " + Math.Abs(m) + "m " + Math.Abs(d) + "d";

            //Dia y Mese del año
            //var dia = 31;
            //var mes = 12;
            ////calculo la fecha que recibo                    
            //if (validarfecha(fecha.value)) {                        
            // Año, mes y dia de la fecha nacimiento
            //var array_fecha = fecha.split("/");
            int anonaci = fechan.Year;
            int mesnaci = fechan.Month;
            int dianaci = fechan.Day;
            dia = optenerdias(mesnaci);// obtiene los dias del mes

            int anoactual = fechac.Year;
            int mesactual = fechac.Month;
            int diaactual = fechac.Day;

            //Calcular edad exacta                        
            if (anoactual >= anonaci)
            {
                // Año actuaal mayor, calcular año trascurridos
                anoedad = anoactual - anonaci;
                // verifico si le resto un año al anoedad por si aun no lo cumplo
                if (mesactual > mesnaci)
                {
                    // Mes actual mayor, calcular mes trascurridos
                    // Obtener los meses de mes actual menos mes de fecha nacimientos                        
                    mesedad = mesactual - mesnaci;
                   
                    //Calcular dias
                    if (diaactual >= dianaci)
                    {
                        // Dia actual mayor, calcular dias trascurridos                         
                        // Ontener los dias de dia fecha acrtual menos dia fecha nacimiento
                        diaedad = diaactual - dianaci;
                    }
                    else
                    {
                        // Restar un mes
                        mesedad = mesedad - 1;
                        // Obtener los dias de "dia fecha nacimientos" menos dia fecha actual                                                        
                        // Sumar los dias que falta de "dia fecha nacimiento" para 30
                        diaedad = diaactual + (dia - dianaci);
                    }
                }
                else // meses actual menor o igual al de nacimiento
                {
                    
                    // Obtener los meses que falta de mes fecha nacimiento para el mes actual                        
                    // Sumar los meses que faltan para 12                        
                    anoedad = anoedad - 1;
                    mesedad = mesactual + (mes - mesnaci);
                 
                    //Calcular dias                        
                    if (diaactual >= dianaci)
                    {
                        // Restar un mes
                       // mesedad = 0;
                        // Dia actual mayor, calcular dias trascurridos                         
                        // Ontener los dias de dia fecha acrtual menos dia fecha nacimiento                            
                        diaedad = diaactual - dianaci;
                        if (mesedad == 12) 
                        {
                            anoedad = anoedad + 1;
                            mesedad = 0;
                        }
                    }
                    else
                    {
                        // Restar un año
                        //anoedad = anoedad - 1;
                        // Restar un mes
                        mesedad = mesedad - 1;
                        // Obtener los dias de "dia fecha nacimientos" menos dia fecha actual                                                        
                        // Sumar los dias que falta de "dia fecha nacimiento" para 30
                        diaedad = diaactual + (dia - dianaci);
                    }
                }
                regresafecha = Math.Abs(anoedad) + "a " + Math.Abs(mesedad) + "m " + Math.Abs(diaedad) + "d";
            }
            else
            {
                //alert('Fecha incorrecta');
                //lb_error.Text = "Fecha incorrecta";
                //txtedad.value = '';
                //texto.value = '';
                regresafecha = "";            
                //}
            }
        }
        
        return regresafecha;
    }
   
    
    public int optenerdias(int mesactual)
    {
        var regresar = 31;
        switch (mesactual)
        {
            case 2:
                regresar = 28;
                break;
            case 4:
                regresar = 30;
                break;
            case 6:
                regresar = 30;
                break;
            case 9:
                regresar = 30;
                break;
            case 11:
                regresar = 30;
                break;
        }
        return regresar;
    }

    public bool val(string var)
    {
        bool regresa = false;
        if (DateTime.Now.Month > 5)
        {
            if (var == "098promo")
            {
                regresa = true;
            }
        }
        else
        {
            regresa = true;
        }
        return regresa;
    }

    public bool verificarPersona(string nombre,string fecha)
    {
        bool regresa = true;
        string query = "Select * from Datos_generales Where Nombre='" + nombre + "' and Convert(varchar,tFnac,103)='" + fecha + "' ";
        datos cl = new datos();
        DataTable dt = new DataTable();
        dt = cl.obtenerdt(query);
        if (dt.Rows.Count > 0) { regresa = false; }
        return regresa;
    }

    //funcion para
    public string regresabit(Boolean cboxtrue)
    {
        string regresa = "0";
        if (cboxtrue) { regresa = "1"; }
        return regresa;
    }
}