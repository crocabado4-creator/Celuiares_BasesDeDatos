using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Sistema_Tienda_Celulares.Datos
{
    public class Conexion
    {
        public static SqlConnection Conectar()
        {
            string cadena = ConfigurationManager
                .ConnectionStrings["ConexionTecnoPhone"]
                .ConnectionString;

            return new SqlConnection(cadena);
        }

        public static DataTable Consultar(
            string consulta, params SqlParameter[] parametros)
        {
            using (SqlConnection con = Conectar())
            using (SqlCommand cmd = new SqlCommand(consulta, con))
            {
                cmd.Parameters.AddRange(parametros);

                DataTable tabla = new DataTable();

                using (SqlDataAdapter adaptador = new SqlDataAdapter(cmd))
                {
                    adaptador.Fill(tabla);
                }

                return tabla;
            }
        }

        public static object Escalar(
            string consulta, params SqlParameter[] parametros)
        {
            using (SqlConnection con = Conectar())
            using (SqlCommand cmd = new SqlCommand(consulta, con))
            {
                cmd.Parameters.AddRange(parametros);

                con.Open();

                return cmd.ExecuteScalar();
            }
        }

        public static int Ejecutar(
            string consulta, params SqlParameter[] parametros)
        {
            using (SqlConnection con = Conectar())
            using (SqlCommand cmd = new SqlCommand(consulta, con))
            {
                cmd.Parameters.AddRange(parametros);

                con.Open();

                return cmd.ExecuteNonQuery();
            }
        }
    }
}