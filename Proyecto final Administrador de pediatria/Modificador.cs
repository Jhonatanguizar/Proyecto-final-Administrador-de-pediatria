using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace Proyecto_final_Administrador_de_pediatria
{
    internal class Modificador
    {
        private readonly string conexionabd;
        public Modificador(string conexionbd)
        {
            conexionbd = conexionabd;
        }
        public void Insertar(string nombre, string apellidop,string apellidom,string fec_nac,string genero, string nombrett, string apellidoptt, string apellidomtt,string fec_nactt, string telefono, string generott)
        {
            const string sql = @";
            insert into (nombre, apellidop, apellidom, fec_nac, genero, nombrett, apellidoptt, apellidomtt, fec_nactt, telefono, generott)
            values(@nombre, @apellidop, @apellidom, @fec_nac, @genero, @nombrett, @apellidoptt, @apellidomtt, @fec_nactt, @telefono, @generott);";
            using (var connection = new MySqlConnection(conexionabd))
            using (var cmd = new MySqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@nombre",nombre);
                cmd.Parameters.AddWithValue("@apellidop",apellidop);
                cmd.Parameters.AddWithValue("@apellidom", apellidom);
                cmd.Parameters.AddWithValue("@fec_nac", fec_nac);
                cmd.Parameters.AddWithValue("@genero", genero);
                cmd.Parameters.AddWithValue("@nombrett", nombrett);
                cmd.Parameters.AddWithValue("@apellidoptt",apellidoptt);
                cmd.Parameters.AddWithValue("@apellidomtt", apellidomtt);
                cmd.Parameters.AddWithValue("@fec_nactt",fec_nactt);
                cmd.Parameters.AddWithValue("@telefono", telefono);
                cmd.Parameters.AddWithValue("@genero", generott);

                connection.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
