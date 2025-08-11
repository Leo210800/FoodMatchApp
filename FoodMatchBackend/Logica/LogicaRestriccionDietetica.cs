// Archivo: FoodMatchBackend.Logica.LogicaRestriccionDietetica.cs

using FoodMatchBackend.AccesoDatos;
using FoodMatchBackend.Modelo.Request;
using FoodMatchBackend.Modelo.Response;
using System;

namespace FoodMatchBackend.Logica
{
    public class LogicaRestriccionDietetica
    {
        public ResAgregarRestriccionDietetica AgregarRestriccionDietetica(ReqAgregarRestriccionDietetica req)
        {
            ResAgregarRestriccionDietetica res = new ResAgregarRestriccionDietetica();

            try
            {
                if (req == null)
                {
                    res.Resultado = false;
                    res.Error = "Request es null";
                }
                else if (string.IsNullOrEmpty(req.RestriccionDietetica.Nombre))
                {
                    res.Resultado = false;
                    res.Error = "Nombre de la restricción dietética faltante";
                }
                else
                {
                    // Instanciar LINQ usando el DataContext generado
                    FoodMatchDataContextDataContext linq = new FoodMatchDataContextDataContext();

                    // Llamar al procedimiento almacenado
                    int resultado = linq.sp_AgregarRestriccion(
                        req.RestriccionDietetica.Nombre
                    );

                    if (resultado == 0)
                    {
                        res.Resultado = false;
                        res.Error = "Error al agregar la restricción dietética en la base de datos";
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
