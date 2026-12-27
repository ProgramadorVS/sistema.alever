using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
using System.Data.Odbc;

/// <summary>
/// Descripción breve de datos
/// </summary>
public class datos
{

	public datos()
	
    {
		//
		// TODO: Agregar aquí la lógica del constructor
		//
	}

    public DataTable obtenerDatos(string id)
    {
        DataTable datos=null;
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;        
        try
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {                
                string consulta = "";
                using (SqlCommand command = new SqlCommand(consulta, con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(command);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                                 
                }
            }
        }
        catch (Exception ex)
        {
            
        }
        return datos;
    }

    public string guardarDatos(string id,string cadenaguardar)
    {
        string valor = "";
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;       
        try
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string consulta = "";
                using (SqlCommand command = new SqlCommand(consulta, con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(command);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                                        
                }
            }
        }
        catch (Exception ex)
        {
            
        }
        return valor;
    }

    public string actulizarDatos(string id,string cadenaguardar)
    {
        string valor = "";
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
        try
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string consulta = "";
                using (SqlCommand command = new SqlCommand(consulta, con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(command);
                    DataTable dt = new DataTable();
                    da.Fill(dt);                    
                }
            }
        }
        catch (Exception ex)
        {
            
        }
        return valor;
    }

    public DataTable obtenerdt(string query)
    {
        DataTable dt = new DataTable();
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
       
        using (SqlConnection con = new SqlConnection(connectionString))
        {
            string consulta = query;
            using (SqlCommand command = new SqlCommand(consulta, con))
            {
                SqlDataAdapter da = new SqlDataAdapter(command);
                    
                da.Fill(dt);
                   
            }
        }
        
        return dt;
    }
    public DataTable obtenerdtmysql(string query)
    {
        DataTable dsMySQL = new DataTable();
        //try
        //{
        string ConStringMySQL = ConfigurationManager.ConnectionStrings["mySQLclinica"].ConnectionString;
        OdbcConnection MySQLConnection = new OdbcConnection(ConStringMySQL);

        string consultaMySQL = "";
        consultaMySQL = query;
        OdbcCommand cmdMySQL = new OdbcCommand(consultaMySQL, MySQLConnection);

        OdbcDataAdapter daMySQL = new OdbcDataAdapter(cmdMySQL);

        daMySQL.Fill(dsMySQL);
        //}
        //catch (Exception ex)
        //{
        //lb_error.Text = "A ocurrido un error inesperado";
        //cls_envioerror envioerror = new cls_envioerror(ex.Message);
        //}
        return dsMySQL;
    }


    public int EjecutaComando(string consulta)

    {
        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
               
                using (SqlCommand command = new SqlCommand(consulta, con))
                {
                    con.Open();
                    command.ExecuteScalar();
                    con.Close();
                    return 1;
                }
            }
        }
        catch (Exception ex)
        {
           return 0;
        }
    }
    public string ObtenerString(string consulta)
    {
        string xRes ="";
        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {

                using (SqlCommand command = new SqlCommand(consulta, con))
                {
                    con.Open();
                    xRes = (String)command.ExecuteScalar();
                    con.Close();
                    return xRes;
                }
            }
        }
        catch (Exception ex)
        {
            return xRes;
        }
    }
    public int ObtenerInteger(string consulta)
    {
        int xRes =0;
        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {

                using (SqlCommand command = new SqlCommand(consulta, con))
                {
                    con.Open();
                    xRes = (int)command.ExecuteScalar();
                    con.Close();
                    return xRes;
                }
            }
        }
        catch (Exception ex)
        {
            return xRes;
        }
    }
}