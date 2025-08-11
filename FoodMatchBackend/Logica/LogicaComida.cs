// Archivo: FoodMatchBackend.Logica.LogicaComida.cs

using FoodMatchBackend.AccesoDatos;
using FoodMatchBackend.Modelo.Request;
using FoodMatchBackend.Modelo.Response;
using System;

namespace FoodMatchBackend.Logica
{
    public class LogicaComida
    {
        public ResAgregarComida AgregarComida(ReqAgregarComida req)
        {
            ResAgregarComida res = new ResAgregarComida();

            try
            {
                if (req == null)
                {
                    res.Resultado = false;
                    res.Error = "Request es null";
                }
                else if (string.IsNullOrEmpty(req.Comida.Nombre))
                {
                    res.Resultado = false;
                    res.Error = "Nombre de la comida faltante";
                }
                else if (string.IsNullOrEmpty(req.Comida.Tipo))
                {
                    res.Resultado = false;
                    res.Error = "Tipo de comida faltante";
                }
                else if (string.IsNullOrEmpty(req.Comida.DetallesPreparacion))
                {
                    res.Resultado = false;
                    res.Error = "Detalles de preparación faltantes";
                }
                else if (string.IsNullOrEmpty(req.Comida.LinkPedido))
                {
                    res.Resultado = false;
                    res.Error = "Link de pedido faltante";
                }
                else
                {
                    // Instanciar LINQ usando el DataContext generado
                    FoodMatchDataContextDataContext linq = new FoodMatchDataContextDataContext();

                    // Llamar al procedimiento almacenado
                    int resultado = linq.sp_AgregarComida(
                        req.Comida.Nombre,
                        req.Comida.Tipo,
                        req.Comida.DetallesPreparacion,
                        req.Comida.LinkPedido
                    );

                    if (resultado == 0)
                    {
                        res.Resultado = false;
                        res.Error = "Error al agregar la comida en la base de datos";
                    }
                    else
                    {
                        res.Resultado = true;
                        res.ComidaID = resultado; // Asignar el ID de la comida si es necesario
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
