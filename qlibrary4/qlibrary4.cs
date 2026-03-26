using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using intra_library;

namespace qlibrary4
{
    public class qfunciones4
    {
        public DataTable dt;
        public String error;

        public bool show_tipos()
        {
            funciones obj = new funciones();
            try
            {
                if (obj.conexion("cons", "select * from tagenandroid with (NOLOCK)"))
                {
                    if (obj.dt.Rows.Count < 1)
                    {
                        error = "Sin Datos";
                        obj.dt.Dispose();
                        obj.dt = null;
                        obj = null;
                        return false;
                    }
                    else
                    {
                        dt = obj.dt.Copy();
                        obj.dt.Dispose();
                        obj.dt = null;
                        obj = null;
                        return true;
                    }
                }
                else
                {
                    error = obj.error;
                    obj.dt.Dispose();
                    obj.error = null;
                    obj = null;
                    return false;
                }
            }
            catch (Exception er)
            {
                error = er.ToString();
                obj = null;
                return false;
            }
        }

        public bool info_combo(String field, String tabla)
        {
            funciones obj = new funciones();
            try
            {
                if (obj.conexion("cons", "select distinct " + field + " from " + tabla + " with (nolock) order by " + field))
                {
                    if (obj.dt.Rows.Count < 1)
                    {
                        error = "Sin Datos";
                        obj.dt.Dispose();
                        obj.dt = null;
                        dt.Dispose();
                        dt = null;
                        obj = null;
                        return false;
                    }
                    else
                    {
                        dt = obj.dt.Copy();
                        obj.dt.Dispose();
                        obj.dt = null;
                        obj = null;
                        return true;
                    }
                }
                else
                {
                    error = obj.error;
                    obj.error = null;
                    obj.dt.Dispose();
                    obj.dt = null;
                    dt.Dispose();
                    dt = null;
                    obj = null;
                    return false;
                }
            }
            catch (Exception er)
            {
                error = er.ToString();
                obj.dt.Dispose();
                obj.dt = null;
                dt.Dispose();
                dt = null;
                obj = null;
                return false;
            }
        }

        public bool info_combo2(String field, String tabla, String marca, String agencia)
        {
            funciones obj = new funciones();
            try
            {
                if (obj.conexion("cons", "select distinct " + field + " from " + tabla + " with (nolock) where marca='" + marca + "' and agencia='" + agencia + "' order by " + field))
                {
                    if (obj.dt.Rows.Count < 1)
                    {
                        error = "Sin Datos";
                        obj.dt.Dispose();
                        obj.dt = null;
                        dt.Dispose();
                        dt = null;
                        obj = null;
                        return false;
                    }
                    else
                    {
                        dt = obj.dt.Copy();
                        obj.dt.Dispose();
                        obj.dt = null;
                        obj = null;
                        return true;
                    }
                }
                else
                {
                    error = obj.error;
                    obj.error = null;
                    obj.dt.Dispose();
                    obj.dt = null;
                    dt.Dispose();
                    dt = null;
                    obj = null;
                    return false;
                }
            }
            catch (Exception er)
            {
                error = er.ToString();
                obj.dt.Dispose();
                obj.dt = null;
                dt.Dispose();
                dt = null;
                obj = null;
                return false;
            }
        }

        public bool info_combo3(String field, String tabla, String marca, String agencia, String tipo, String fecha1, String fecha2)
        {
            funciones obj = new funciones();
            try
            {
                //if (obj.conexion("cons", "select distinct " + field + " from " + tabla + " with (nolock) where marca='" + marca + "' and agencia='" + agencia + "' and tipoenc='" + tipo + "' and " + field + " <> '' and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime,'" + fecha1 + "', 103) and CONVERT(SmallDateTime,'" + fecha2 + "', 103) order by " + field))
                //if (obj.conexion("cons", "select distinct " + field + " from " + tabla + " with (nolock) where marca='" + marca + "' and agencia='" + agencia + "' and tipoenc='" + tipo + "' and " + field + " <> '' and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime,'" + fecha1 + "', 103) and CONVERT(SmallDateTime,'" + fecha2 + "', 103) order by " + field))
                String sql3;
                String[] pedazos1, pedazos2;
                pedazos1 = fecha1.Split('/');
                String dia1 = pedazos1[0];
                pedazos1 = fecha2.Split('/');
                String dia2 = pedazos1[0];

                if (agencia == "TODAS") sql3 = "select distinct " + field + " from " + tabla + " with (nolock) where marca='" + marca + "' and tipoenc='" + tipo + "' and " + field + " <> '' and CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(" + dia1 + " AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(" + dia2 + " AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + fecha1 + "', 103) and CONVERT(SmallDateTime, '" + fecha2 + "', 103) order by " + field;
                else sql3 = "select distinct " + field + " from " + tabla + " with (nolock) where marca='" + marca + "' and agencia='" + agencia + "' and tipoenc='" + tipo + "' and " + field + " <> '' and CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(" + dia1 + " AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(" + dia2 + " AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + fecha1 + "', 103) and CONVERT(SmallDateTime, '" + fecha2 + "', 103) order by " + field;

                if (obj.conexion("cons", sql3))
                {
                    if (obj.dt.Rows.Count < 1)
                    {
                        error = "Sin Datos";
                        obj.dt.Dispose();
                        obj.dt = null;
                        //dt.Dispose();
                        dt = null;
                        obj = null;
                        return false;
                    }
                    else
                    {
                        dt = obj.dt.Copy();
                        obj.dt.Dispose();
                        obj.dt = null;
                        obj = null;
                        return true;
                    }
                }
                else
                {
                    error = obj.error;
                    obj.error = null;
                    obj.dt.Dispose();
                    obj.dt = null;
                    dt.Dispose();
                    dt = null;
                    obj = null;
                    return false;
                }
            }
            catch (Exception er)
            {
                error = er.ToString();
                obj.dt.Dispose();
                obj.dt = null;
                dt.Dispose();
                dt = null;
                obj = null;
                return false;
            }
        }

        public bool show_fotos()
        {
            funciones obj = new funciones();
            try
            {
                if (obj.conexion("cons", "select fachada,croquis from tgal1 with (NOLOCK)"))
                {
                    if (obj.dt.Rows.Count < 1)
                    {
                        error = "Sin Datos";
                        obj.dt.Dispose();
                        obj.dt = null;
                        obj = null;
                        return false;
                    }
                    else
                    {
                        dt = obj.dt.Copy();
                        obj.dt.Dispose();
                        obj.dt = null;
                        obj = null;
                        return true;
                    }
                }
                else
                {
                    error = obj.error;
                    obj.dt.Dispose();
                    obj.error = null;
                    obj = null;
                    return false;
                }
            }
            catch (Exception er)
            {
                error = er.ToString();
                obj = null;
                return false;
            }
        }

        public bool insert_tipo(String marca, String lugar, String coord1, String coord2, String tel, String fac, String croq, String minemp, String odbc)
        {
            funciones obj = new funciones();
            if (obj.conexion("mod", "insert into tagenandroid values('" + marca + "','" + lugar + "','" + coord1 + "','" + coord2 + "','" + tel + "','" + fac + "','" + croq + "','" + minemp + "','" + odbc + "')"))
            {
                obj = null;
                return true;
            }
            else
            {
                error = "Error insertar tipo: " + obj.error;
                obj.error = null;
                obj = null;
                return false;
            }
        }

        public bool insert_fuente(String marca, String agencia, String iduser, String nombre, String tel, String email, String vendedor, String fuente, String fecha, String hora, String acuenta, String modelo, String clavevend, String emailvend)
        {
            funciones obj = new funciones();
            if (obj.conexion("mod", "insert into tfuentes values('" + marca + "','" + agencia + "','" + iduser + "','" + nombre + "','" + tel + "','" + email + "','" + vendedor + "','" + fuente + "','" + fecha + "','" + hora + "','" + acuenta + "','" + modelo + "','" + clavevend + "','" + emailvend + "')"))
            {
                if (obj.conexion("cons", "select max(id) from tfuentes"))
                {
                    if (obj.dt.Rows.Count < 1)
                    {
                        //
                    }
                    else
                    {
                        String maxid = obj.dt.Rows[0][0].ToString();
                        obj.dt.Dispose();
                        obj.dt = null;
                        if (obj.conexion("mod", "insert into tmod values('" + maxid + "','insert','" + DateTime.Now.ToString("dd/MM/yyyy") + "','" + DateTime.Now.ToString("HH:mm") + "')"))
                        {
                            //
                        }
                        else
                        {
                            //
                        }
                        obj = null;
                    }
                }

                return true;
            }
            else
            {
                error = "Error insertar tfuentes: " + obj.error;
                obj.error = null;
                obj = null;
                return false;
            }
        }

        public bool insert_fuentegolfo(String marca, String agencia, String iduser, String nombre, String tel, String email, String vendedor, String fuente, String fecha, String hora, String acuenta, String modelo, String clavevend, String emailvend)
        {
            funciones obj = new funciones();
            if (obj.conexion("mod", "insert into Tfuentesgolfo values('" + marca + "','" + agencia + "','" + iduser + "','" + nombre + "','" + tel + "','" + email + "','" + vendedor + "','" + fuente + "','" + fecha + "','" + hora + "','" + acuenta + "','" + modelo + "','" + clavevend + "','" + emailvend + "')"))
            {
                if (obj.conexion("cons", "select max(id) from Tfuentesgolfo"))
                {
                    if (obj.dt.Rows.Count < 1)
                    {
                        //
                    }
                    else
                    {
                        String maxid = obj.dt.Rows[0][0].ToString();
                        obj.dt.Dispose();
                        obj.dt = null;
                        if (obj.conexion("mod", "insert into tmodgolfo values('" + maxid + "','insert','" + DateTime.Now.ToString("dd/MM/yyyy") + "','" + DateTime.Now.ToString("HH:mm") + "')"))
                        {
                            //
                        }
                        else
                        {
                            //
                        }
                        obj = null;
                    }
                }

                return true;
            }
            else
            {
                error = "Error insertar tfuentes: " + obj.error;
                obj.error = null;
                obj = null;
                return false;
            }
        }

        public bool insert_fuente3(String marca, String agencia, String iduser, String nombre, String tel, String email, String vendedor, String fuente, String fecha, String hora, String acuenta, String modelo)
        {
            funciones obj = new funciones();
            if (obj.conexion("mod", "insert into tfuentes3 values('" + marca + "','" + agencia + "','" + iduser + "','" + nombre + "','" + tel + "','" + email + "','" + vendedor + "','" + fuente + "','" + fecha + "','" + hora + "','" + acuenta + "','" + modelo + "')"))
            {
                if (obj.conexion("cons", "select max(id) from tfuentes3"))
                {
                    if (obj.dt.Rows.Count < 1)
                    {
                        //
                    }
                    else
                    {
                        String maxid = obj.dt.Rows[0][0].ToString();
                        obj.dt.Dispose();
                        obj.dt = null;
                        if (obj.conexion("mod", "insert into tmod3 values('" + maxid + "','insert','" + DateTime.Now.ToString("dd/MM/yyyy") + "','" + DateTime.Now.ToString("HH:mm") + "')"))
                        {
                            //
                        }
                        else
                        {
                            //
                        }
                        obj = null;
                    }
                }

                return true;
            }
            else
            {
                error = "Error insertar tfuentes: " + obj.error;
                obj.error = null;
                obj = null;
                return false;
            }
        }

        public bool editar_tipo(int ids, String marca, String lug, String cord1, String cord2, String tel, String minemp, String odbc)
        {
            funciones obj = new funciones();
            if (obj.conexion("mod", "update tagenandroid set marca='" + marca + "', lugaragen='" + lug + "', coord1='" + cord1 + "', coord2='" + cord2 + "', telefono='" + tel + "', minepresas='" + minemp + "', odbc='" + odbc + "' where id=" + ids))
            {
                obj = null;
                return true;
            }
            else
            {
                error = "Error insertar tipo: " + obj.error;
                obj.error = null;
                obj = null;
                return false;
            }
        }

        public bool editar_fuente(String idquest, String marca, String agencia, String iduser, String nombre, String tel, String email, String vendedor, String fuente, String fecha, String hora, String acuenta, String modelo, String data, String clavevend, String emailvend)
        {
            funciones obj = new funciones();
            if (obj.conexion("mod", "update tfuentes set marca='" + marca + "', agencia='" + agencia + "', usuario='" + iduser + "', nombre='" + nombre + "', telefono='" + tel + "', email='" + email + "', vendedor='" + vendedor + "', fuente='" + fuente + "', fecha='" + fecha + "', hora='" + hora + "', acuenta='" + acuenta + "', modelo='" + modelo + "', clavevend='" + clavevend + "', emailvend='" + emailvend + "' where id=" + idquest))
            {
                if (obj.conexion("mod", "insert into tmod values('" + idquest + "','edit','" + DateTime.Now.ToString("dd/MM/yyyy") + "','" + DateTime.Now.ToString("HH:mm") + "')"))
                {
                    String[] lasfuentes = { "Call Center", "Cliente Anterior", "Evento", "FaceBook", "Mailing", "Web Planta", "Web CarOne", "Panoramico", "app carone", "Prensa", "Radio", "Referencia", "Revista", "Televisión", "Volante", "Citas R.R.S.S.", "Flotillas", "Punto de Venta", "Pantalla Digital", "Google" };
                    String[] losdatos = data.Split(new[] { "%|" }, StringSplitOptions.None);
                    int j;
                    for (j = 0; j < lasfuentes.Length; j++)
                    {
                        if (losdatos[5] == lasfuentes[j]) break;
                    }

                    String lafuente = j.ToString();

                    if (obj.conexion("mod", "insert into tfuentes2 values(" + losdatos[0] + ",'" + marca + "','" + agencia + "','" + iduser + "','" + losdatos[1] + "','" + losdatos[2] + "','" + losdatos[3] + "','" + losdatos[4] + "','" + lafuente + "','" + losdatos[6] + "','" + losdatos[7] + "','" + losdatos[8] + "','" + losdatos[9] + "')"))
                    {
                        //
                    }
                    else
                    {
                        error = "Error insertar tfuentes: " + obj.error;
                    }
                }
                else
                {
                    //
                }
                obj = null;

                return true;
            }
            else
            {
                error = "Error insertar tfuentes: " + obj.error;
                obj.error = null;
                obj = null;
                return false;
            }
        }

        public bool editar_fuente_filtro(String idquest, String marca, String agencia, String iduser, String nombre, String tel, String email, String vendedor, String acuenta, String modelo, String data, String clavevend, String emailvend)
        {
            funciones obj = new funciones();
            if (obj.conexion("mod", "update tfuentes set marca='" + marca + "', agencia='" + agencia + "', usuario='" + iduser + "', nombre='" + nombre + "', telefono='" + tel + "', email='" + email + "', vendedor='" + vendedor + "', acuenta='" + acuenta + "', modelo='" + modelo + "', clavevend='" + clavevend + "', emailvend='" + emailvend + "' where id=" + idquest))
            {
                if (obj.conexion("mod", "insert into tmod values('" + idquest + "','edit','" + DateTime.Now.ToString("dd/MM/yyyy") + "','" + DateTime.Now.ToString("HH:mm") + "')"))
                {
                    String[] lasfuentes = { "Call Center", "Cliente Anterior", "Evento", "FaceBook", "Mailing", "Web Planta", "Web CarOne", "Panoramico", "app carone", "Prensa", "Radio", "Referencia", "Revista", "Televisión", "Volante", "Citas R.R.S.S.", "Flotillas", "Punto de Venta", "Pantalla Digital", "Google" };
                    String[] losdatos = data.Split(new[] { "%|" }, StringSplitOptions.None);
                    int j;
                    for (j = 0; j < lasfuentes.Length; j++)
                    {
                        if (losdatos[5] == lasfuentes[j]) break;
                    }

                    String lafuente = j.ToString();

                    if (obj.conexion("mod", "insert into tfuentes2 values(" + losdatos[0] + ",'" + marca + "','" + agencia + "','" + iduser + "','" + losdatos[1] + "','" + losdatos[2] + "','" + losdatos[3] + "','" + losdatos[4] + "','" + lafuente + "','" + losdatos[6] + "','" + losdatos[7] + "','" + losdatos[8] + "','" + losdatos[9] + "')"))
                    {
                        //
                    }
                    else
                    {
                        error = "Error insertar tfuentes: " + obj.error;
                    }
                }
                else
                {
                    //
                }
                obj = null;

                return true;
            }
            else
            {
                error = "Error insertar tfuentes: " + obj.error;
                obj.error = null;
                obj = null;
                return false;
            }
        }

        public bool editar_fuentegolfo(String idquest, String marca, String agencia, String iduser, String nombre, String tel, String email, String vendedor, String fuente, String fecha, String hora, String acuenta, String modelo, String data, String clavevend, String emailvend)
        {
            funciones obj = new funciones();
            if (obj.conexion("mod", "update Tfuentesgolfo set marca='" + marca + "', agencia='" + agencia + "', usuario='" + iduser + "', nombre='" + nombre + "', telefono='" + tel + "', email='" + email + "', vendedor='" + vendedor + "', fuente='" + fuente + "', fecha='" + fecha + "', hora='" + hora + "', acuenta='" + acuenta + "', modelo='" + modelo + "', clavevend='" + clavevend + "', emailvend='" + emailvend + "' where id=" + idquest))
            {
                if (obj.conexion("mod", "insert into tmodgolfo values('" + idquest + "','edit','" + DateTime.Now.ToString("dd/MM/yyyy") + "','" + DateTime.Now.ToString("HH:mm") + "')"))
                {
                    String[] lasfuentes = { "Call Center", "Cliente Anterior", "Evento", "FaceBook", "Mailing", "Web Planta", "Web CarOne", "Panoramico", "app carone", "Prensa", "Radio", "Referencia", "Revista", "Televisión", "Volante", "Citas R.R.S.S.", "Flotillas", "Punto de Venta", "Pantalla Digital", "Google" };
                    String[] losdatos = data.Split(new[] { "%|" }, StringSplitOptions.None);
                    int j;
                    for (j = 0; j < lasfuentes.Length; j++)
                    {
                        if (losdatos[5] == lasfuentes[j]) break;
                    }

                    String lafuente = j.ToString();

                    if (obj.conexion("mod", "insert into Tfuentes2golfo values(" + losdatos[0] + ",'" + marca + "','" + agencia + "','" + iduser + "','" + losdatos[1] + "','" + losdatos[2] + "','" + losdatos[3] + "','" + losdatos[4] + "','" + lafuente + "','" + losdatos[6] + "','" + losdatos[7] + "','" + losdatos[8] + "','" + losdatos[9] + "')"))
                    {
                        //
                    }
                    else
                    {
                        error = "Error insertar tfuentes: " + obj.error;
                    }
                }
                else
                {
                    //
                }
                obj = null;

                return true;
            }
            else
            {
                error = "Error insertar tfuentes: " + obj.error;
                obj.error = null;
                obj = null;
                return false;
            }
        }

        public bool editar_fuente3(String idquest, String marca, String agencia, String iduser, String nombre, String tel, String email, String vendedor, String fuente, String fecha, String hora, String acuenta, String modelo, String data)
        {
            funciones obj = new funciones();
            if (obj.conexion("mod", "update tfuentes3 set marca='" + marca + "', agencia='" + agencia + "', usuario='" + iduser + "', nombre='" + nombre + "', telefono='" + tel + "', email='" + email + "', vendedor='" + vendedor + "', fuente='" + fuente + "', fecha='" + fecha + "', hora='" + hora + "', acuenta='" + acuenta + "', modelo='" + modelo + "' where id=" + idquest))
            {
                if (obj.conexion("mod", "insert into tmod3 values('" + idquest + "','edit','" + DateTime.Now.ToString("dd/MM/yyyy") + "','" + DateTime.Now.ToString("HH:mm") + "')"))
                {
                    String[] lasfuentes = { "Call Center", "Cliente Anterior", "Evento", "FaceBook", "Mailing", "Web Planta", "Web CarOne", "Panoramico", "app carone", "Prensa", "Radio", "Referencia", "Revista", "Televisión", "Volante", "Citas R.R.S.S.", "Flotillas", "Punto de Venta", "Pantalla Digital", "Google" };
                    String[] losdatos = data.Split(new[] { "%|" }, StringSplitOptions.None);
                    int j;
                    for (j = 0; j < lasfuentes.Length; j++)
                    {
                        if (losdatos[5] == lasfuentes[j]) break;
                    }

                    String lafuente = j.ToString();

                    if (obj.conexion("mod", "insert into tfuentes4 values(" + losdatos[0] + ",'" + marca + "','" + agencia + "','" + iduser + "','" + losdatos[1] + "','" + losdatos[2] + "','" + losdatos[3] + "','" + losdatos[4] + "','" + lafuente + "','" + losdatos[6] + "','" + losdatos[7] + "','" + losdatos[8] + "','" + losdatos[9] + "')"))
                    {
                        //
                    }
                    else
                    {
                        error = "Error insertar tfuentes: " + obj.error;
                    }
                }
                else
                {
                    //
                }
                obj = null;

                return true;
            }
            else
            {
                error = "Error insertar tfuentes: " + obj.error;
                obj.error = null;
                obj = null;
                return false;
            }
        }


        public bool editar_fuente3_filtro(String idquest, String marca, String agencia, String iduser, String nombre, String tel, String email, String vendedor, String acuenta, String modelo, String data, String clavevend, String emailvend)
        {
            funciones obj = new funciones();
            if (obj.conexion("mod", "update tfuentes3 set marca='" + marca + "', agencia='" + agencia + "', usuario='" + iduser + "', nombre='" + nombre + "', telefono='" + tel + "', email='" + email + "', vendedor='" + vendedor + "', acuenta='" + acuenta + "', modelo='" + modelo + "', clavevend='" + clavevend + "', emailvend='" + emailvend + "' where id=" + idquest))
            {
                if (obj.conexion("mod", "insert into tmod3 values('" + idquest + "','edit','" + DateTime.Now.ToString("dd/MM/yyyy") + "','" + DateTime.Now.ToString("HH:mm") + "')"))
                {
                    String[] lasfuentes = { "Call Center", "Cliente Anterior", "Evento", "FaceBook", "Mailing", "Web Planta", "Web CarOne", "Panoramico", "app carone", "Prensa", "Radio", "Referencia", "Revista", "Televisión", "Volante", "Citas R.R.S.S.", "Flotillas", "Punto de Venta", "Pantalla Digital", "Google" };
                    String[] losdatos = data.Split(new[] { "%|" }, StringSplitOptions.None);
                    int j;
                    for (j = 0; j < lasfuentes.Length; j++)
                    {
                        if (losdatos[5] == lasfuentes[j]) break;
                    }

                    String lafuente = j.ToString();

                    if (obj.conexion("mod", "insert into tfuentes4 values(" + losdatos[0] + ",'" + marca + "','" + agencia + "','" + iduser + "','" + losdatos[1] + "','" + losdatos[2] + "','" + losdatos[3] + "','" + losdatos[4] + "','" + lafuente + "','" + losdatos[6] + "','" + losdatos[7] + "','" + losdatos[8] + "','" + losdatos[9] + "')"))
                    {
                        //
                    }
                    else
                    {
                        error = "Error insertar tfuentes: " + obj.error;
                    }
                }
                else
                {
                    //
                }
                obj = null;

                return true;
            }
            else
            {
                error = "Error insertar tfuentes: " + obj.error;
                obj.error = null;
                obj = null;
                return false;
            }

            /*****funciones obj = new funciones();
            if (obj.conexion("mod", "update tfuentes3 set marca='" + marca + "', agencia='" + agencia + "', usuario='" + iduser + "', nombre='" + nombre + "', telefono='" + tel + "', email='" + email + "', vendedor='" + vendedor + "', fuente='" + fuente + "', fecha='" + fecha + "', hora='" + hora + "', acuenta='" + acuenta + "', modelo='" + modelo + "' where id=" + idquest))
            {
                if (obj.conexion("mod", "insert into tmod3 values('" + idquest + "','edit','" + DateTime.Now.ToString("dd/MM/yyyy") + "','" + DateTime.Now.ToString("HH:mm") + "')"))
                {
                    String[] lasfuentes = { "Call Center", "Cliente Anterior", "Evento", "FaceBook", "Mailing", "Web Planta", "Web CarOne", "Panoramico", "app carone", "Prensa", "Radio", "Referencia", "Revista", "Televisión", "Volante", "Citas R.R.S.S.", "Flotillas", "Punto de Venta", "Pantalla Digital", "Google" };
                    String[] losdatos = data.Split(new[] { "%|" }, StringSplitOptions.None);
                    int j;
                    for (j = 0; j < lasfuentes.Length; j++)
                    {
                        if (losdatos[5] == lasfuentes[j]) break;
                    }

                    String lafuente = j.ToString();

                    if (obj.conexion("mod", "insert into tfuentes4 values(" + losdatos[0] + ",'" + marca + "','" + agencia + "','" + iduser + "','" + losdatos[1] + "','" + losdatos[2] + "','" + losdatos[3] + "','" + losdatos[4] + "','" + lafuente + "','" + losdatos[6] + "','" + losdatos[7] + "','" + losdatos[8] + "','" + losdatos[9] + "')"))
                    {
                        //
                    }
                    else
                    {
                        error = "Error insertar tfuentes: " + obj.error;
                    }
                }
                else
                {
                    //
                }
                obj = null;

                return true;
            }
            else
            {
                error = "Error insertar tfuentes: " + obj.error;
                obj.error = null;
                obj = null;
                return false;
            }***/
        }


        public bool borrar_tipo(int ids)
        {
            funciones obj = new funciones();
            if (obj.conexion("mod", "delete from tagenandroid where id=" + ids))
            {
                //existeono(fot1);
                //existeono(fot2);



                /*if (obj.conexion("cons", "select * from tagenandroid where id > " + ids + " order by id"))
                {
                    if (obj.dt.Rows.Count < 1)
                    {
                        error = "Vacio";
                        obj.dt.Dispose();
                        obj.dt = null;
                        obj = null;
                        return false;
                    }
                    else
                    {
                        int i;
                        String arch1, arch2;
                        for (i = 0; i < obj.dt.Rows.Count; i++)
                        {
                            arch1 = index + "a" + Path.GetExtension(obj.dt.Rows[i][2].ToString());
                            arch2 = index + "b" + Path.GetExtension(obj.dt.Rows[i][3].ToString());

                            //archivos
                            ///////File.Copy(System.Web.HttpContext.Current.Server.MapPath(@".\..\img\galerias" + @"\" + obj.dt.Rows[i][2].ToString()), System.Web.HttpContext.Current.Server.MapPath(@".\..\img\galerias" + @"\" + arch1));
                            ///////File.Copy(System.Web.HttpContext.Current.Server.MapPath(@".\..\img\galerias" + @"\" + obj.dt.Rows[i][3].ToString()), System.Web.HttpContext.Current.Server.MapPath(@".\..\img\galerias" + @"\" + arch2));
                            existeono(obj.dt.Rows[i][2].ToString());
                            existeono(obj.dt.Rows[i][3].ToString());
                            //registros
                            if (!obj.conexion("mod", "update Tgal1 set fachada='" + arch1 + "',croquis='" + arch2 + "' where id=" + obj.dt.Rows[i][0].ToString()))
                            {
                                error = obj.error;
                                obj.error = null;
                                obj = null;
                                return false;
                            }
                            index++;
                        }

                        obj.dt.Dispose();
                        obj.dt = null;
                        obj = null;
                        return true;
                    }
                }
                else
                {
                    error = obj.error;
                    obj.error = null;
                    obj = null;
                    return false;
                }*/

                return true;
            }
            else
            {
                error = "Error borrar agencia: " + obj.error;
                obj.error = null;
                obj = null;
                return false;
            }
        }

        private void existeono(String arch)
        {
            /////if (File.Exists(System.Web.HttpContext.Current.Server.MapPath("~/img/galerias/" + arch))) File.Delete(System.Web.HttpContext.Current.Server.MapPath(@".\..\img\galerias" + @"\" + arch));
        }

    }
}