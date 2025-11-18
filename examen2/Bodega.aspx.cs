using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.DynamicData;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace examen2
{
    public partial class Bodega : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void LlenarGrid()
        {
            string constr = ConfigurationManager.ConnectionStrings["Conection"].ConnectionString;
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM Bodega", con))
            {
                con.Open();
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    GridView1.DataSource = rdr;
                    GridView1.DataBind();
                }
            }
        }

        protected void bguardar_Click(object sender, EventArgs e)
        {
      

            string connectionString = ConfigurationManager.ConnectionStrings["Conection"].ConnectionString;

            using (SqlConnection conexion = new SqlConnection(connectionString))
            using (SqlCommand comando = new SqlCommand(
                "INSERT INTO Bodega ( nombre, ubicacion) " +
                "VALUES (@nombre, @ubicacion)", conexion))
            {
              
                comando.Parameters.AddWithValue("@nombre", tdescripcon.Text.Trim());
                comando.Parameters.AddWithValue("@ubicacion", tubicacion.Text.Trim());


                try
                {
                    conexion.Open();
                    comando.ExecuteNonQuery();
                    LlenarGrid();
                  //  JavaScriptHelper.MostrarAlerta(this, "Paciente ingresado correctamente.");
                }
                catch (Exception ex)
                {
                   // JavaScriptHelper.MostrarAlerta(this, "Error al ingresar paciente: " + ex.Message);
                }
            }
        }

        protected void beliminar_Click(object sender, EventArgs e)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["Conection"].ConnectionString;

            using (SqlConnection conexion = new SqlConnection(connectionString))
            using (SqlCommand comando = new SqlCommand(
                "DELETE  Bodega WHERE ID = @ID", conexion))
            {

                comando.Parameters.AddWithValue("@ID", tcodigo.Text.Trim());
                


                try
                {
                    conexion.Open();
                    comando.ExecuteNonQuery();
                    LlenarGrid();
                    //  JavaScriptHelper.MostrarAlerta(this, "Paciente ingresado correctamente.");
                }
                catch (Exception ex)
                {
                    // JavaScriptHelper.MostrarAlerta(this, "Error al ingresar paciente: " + ex.Message);
                }
            }
        }

        protected void bmodificar_Click(object sender, EventArgs e)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["Conection"].ConnectionString;

            using (SqlConnection conexion = new SqlConnection(connectionString))
            using (SqlCommand comando = new SqlCommand(
                "UPDATE  Bodega SET NOMBRE = @NOMBRE WHERE ID = @ID", conexion))
            {

                comando.Parameters.AddWithValue("@ID", tcodigo.Text.Trim());
                comando.Parameters.AddWithValue("@NOMBRE", tdescripcon.Text.Trim());


                try
                {
                    conexion.Open();
                    comando.ExecuteNonQuery();
                    LlenarGrid();
                    //  JavaScriptHelper.MostrarAlerta(this, "Paciente ingresado correctamente.");
                }
                catch (Exception ex)
                {
                    // JavaScriptHelper.MostrarAlerta(this, "Error al ingresar paciente: " + ex.Message);
                }
            }
        }
    }
}