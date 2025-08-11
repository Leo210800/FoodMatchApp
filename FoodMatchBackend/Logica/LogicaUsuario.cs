using FoodMatchBackend.Modelo.Request;
using FoodMatchBackend.Modelo.Response;
using FoodMatchBackend.Modelo; // Asegúrate de que este es el namespace correcto
using System;
using FoodMatchBackend.AccesoDatos;

namespace FoodMatchBackend.Logica
{
    public class LogicaUsuario
    {
        public ResInsertarUsuario InsertarUsuario(ReqInsertarUsuario req)
        {
            ResInsertarUsuario res = new ResInsertarUsuario();

            try
            {
                if (req == null)
                {
                    res.Resultado = false;
                    res.Error = "Request es null";
                }
                else if (string.IsNullOrEmpty(req.Usuario.Nombre))
                {
                    res.Resultado = false;
                    res.Error = "Nombre del usuario faltante";
                }
                else if (string.IsNullOrEmpty(req.Usuario.Email))
                {
                    res.Resultado = false;
                    res.Error = "Email del usuario faltante";
                }
                else if (string.IsNullOrEmpty(req.Usuario.Contrasena))
                {
                    res.Resultado = false;
                    res.Error = "Contraseña del usuario faltante";
                }
                else
                {
                    // Instanciar LINQ 
                    FoodMatchDataContextDataContext linq = new FoodMatchDataContextDataContext();

                    // Llamar al procedimiento almacenado
                    int idReturn = linq.sp_AgregarUsuario(
                        req.Usuario.Nombre,
                        req.Usuario.Email,
                        req.Usuario.Contrasena
                    );

                    if (idReturn == 0)
                    {
                        res.Resultado = false;
                        res.Error = "Error en la base de datos";
                    }
                    else
                    {
                        res.Resultado = true;
                    }
                }
            }
            catch (Exception ex)
            {
                res.Resultado = false;
                res.Error = "Error: " + ex.Message;
            }

            return res;
        }
    }
}
