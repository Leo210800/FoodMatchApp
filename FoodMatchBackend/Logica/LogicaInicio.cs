using FoodMatchBackend.AccesoDatos;
using FoodMatchBackend.Modelo.Request;
using FoodMatchBackend.Modelo.Response;
using System;
using System.Linq;

namespace FoodMatchBackend.Logica
{
    public class LogicaInicio
    {
        public ResVerificarLogin VerificarLogin(ReqVerificarLogin req)
        {
            ResVerificarLogin res = new ResVerificarLogin();

            try
            {
                if (req == null)
                {
                    res.resultado = false;
                    res.error = "Request es null";
                }
                else if (string.IsNullOrEmpty(req.Email))
                {
                    res.resultado = false;
                    res.error = "Email del usuario faltante";
                }
                else if (string.IsNullOrEmpty(req.Contrasena))
                {
                    res.resultado = false;
                    res.error = "Contraseña del usuario faltante";
                }
                else
                {
                    FoodMatchDataContextDataContext linq = new FoodMatchDataContextDataContext ();

                  
                    var result = linq.sp_Inicio(req.Email, req.Contrasena).SingleOrDefault();

                   
                    if (result != null && result.Resultado == 1)
                    {
                        res.resultado = true;
                    }
                    else
                    {
                        res.resultado = false;
                        res.error = "Credenciales inválidas";
                    }
                }
            }
            catch (Exception ex)
            {
                res.resultado = false;
                res.error = "Error: " + ex.Message;
            }

            return res;
        }
    }
}
