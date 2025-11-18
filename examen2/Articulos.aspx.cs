using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace examen2
{
    public partial class Articulos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void LlenarGrid()
        {
            string constr = ConfigurationManager.ConnectionStrings["Conection"].ConnectionString;
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM Articulo", con))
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
            string connectionString = ConfigurationManager.ConnectionStrings["Conexion"].ConnectionString;

            using (SqlConnection conexion = new SqlConnection(connectionString))
            using (SqlCommand comando = new SqlCommand(
                "INSERT INTO Articulo ( descripcion, precio, cantidad) " +
                "VALUES ( @descripcion, @precio, @cantidad)", conexion))
            {

                comando.Parameters.AddWithValue("@descripcion", tdescripcion.Text.Trim());
                comando.Parameters.AddWithValue("@precio", tprecio.Text.Trim());
                comando.Parameters.AddWithValue("@cantidad", tcantidad.Text.Trim());



                try
                {
                    conexion.Open();
                    comando.ExecuteNonQuery();
                    LlenarGrid();
                    //JavaScriptHelper.MostrarAlerta(this, "Paciente ingresado correctamente.");
                }
                catch (Exception ex)
                {
                    // JavaScriptHelper.MostrarAlerta(this, "Error al ingresar paciente: " + ex.Message);
                }
            }
        }

        protected void beliminar_Click(object sender, EventArgs e)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["Conexion"].ConnectionString;

            using (SqlConnection conexion = new SqlConnection(connectionString))
            using (SqlCommand comando = new SqlCommand(
                "DELETE  Articulo  WHERE ID= @ID", conexion))
            {

                comando.Parameters.AddWithValue("@ID", tcodigo.Text.Trim());



                try
                {
                    conexion.Open();
                    comando.ExecuteNonQuery();
                    LlenarGrid();
                    //JavaScriptHelper.MostrarAlerta(this, "Paciente ingresado correctamente.");
                }
                catch (Exception ex)
                {
                    // JavaScriptHelper.MostrarAlerta(this, "Error al ingresar paciente: " + ex.Message);
                }
            }
        }

        protected void bmodificar_Click(object sender, EventArgs e)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["Conexion"].ConnectionString;

            using (SqlConnection conexion = new SqlConnection(connectionString))
            using (SqlCommand comando = new SqlCommand(
                "UPDATE  Articulo SET DESCRIPCION = @DESCRIPCION WHERE ID= @ID", conexion))
            {

                comando.Parameters.AddWithValue("@ID", tcodigo.Text.Trim());
                comando.Parameters.AddWithValue("@DESCRIPCION", tdescripcion.Text.Trim());
                comando.Parameters.AddWithValue("@PRECIO", tprecio.Text.Trim());
                comando.Parameters.AddWithValue("@CANTIDAD", tcantidad.Text.Trim());



                try
                {
                    conexion.Open();
                    comando.ExecuteNonQuery();
                    LlenarGrid();
                    //JavaScriptHelper.MostrarAlerta(this, "Paciente ingresado correctamente.");
                }
                catch (Exception ex)
                {
                    // JavaScriptHelper.MostrarAlerta(this, "Error al ingresar paciente: " + ex.Message);
                }
            }
        }
    }
}