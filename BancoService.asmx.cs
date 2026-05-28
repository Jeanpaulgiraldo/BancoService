using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Diagnostics;
using System.Data.SqlClient;
using System.Data;

namespace BancoService
{
    // Resultado estructurado para operaciones
    public class OperationResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public decimal Saldo { get; set; }
    }

    [WebService(Namespace = "http://banco.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    public class BancoService : System.Web.Services.WebService
    {
        // Cadena de conexión a tu servidor local
        string connectionString = @"Server=DESKTOP-91SSA77\SQLEXPRESS;Database=Banco;Integrated Security=True";

        [WebMethod]
        public bool VerificarSaldoParaCompra(string numeroCuenta, string tipoCuenta, decimal montoCompra)
        {
            numeroCuenta = numeroCuenta?.Trim();
            tipoCuenta = tipoCuenta?.Trim();

            bool puedeComprar = false;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT Saldo FROM Cuenta WHERE NumeroCuenta = @num AND TipoCuenta = @tipo";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@num", (object)numeroCuenta ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@tipo", (object)tipoCuenta ?? DBNull.Value);

                    try
                    {
                        conn.Open();
                        object resultado = cmd.ExecuteScalar();

                        if (resultado != null && resultado != DBNull.Value)
                        {
                            decimal saldoActual = Convert.ToDecimal(resultado);
                            Trace.WriteLine($"VerificarSaldo: Cuenta={numeroCuenta}, Tipo={tipoCuenta}, Saldo={saldoActual}, MontoCompra={montoCompra}");
                            if (saldoActual >= montoCompra)
                            {
                                puedeComprar = true;
                            }

        [WebMethod(Description = "Crea una cuenta y devuelve un resultado estructurado.")]
        public OperationResult CrearCuentaEx(string numeroCuenta, string tipoCuenta, decimal saldoInicial)
        {
            numeroCuenta = numeroCuenta?.Trim();
            tipoCuenta = tipoCuenta?.Trim();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    using (SqlCommand check = new SqlCommand("SELECT COUNT(1) FROM Cuenta WHERE NumeroCuenta = @num AND TipoCuenta = @tipo", conn))
                    {
                        check.Parameters.AddWithValue("@num", (object)numeroCuenta ?? DBNull.Value);
                        check.Parameters.AddWithValue("@tipo", (object)tipoCuenta ?? DBNull.Value);
                        int existe = Convert.ToInt32(check.ExecuteScalar());
                        if (existe > 0)
                        {
                            return new OperationResult { Success = false, Message = "La cuenta ya existe.", Saldo = 0m };
                        }
                    }

                    using (SqlCommand insert = new SqlCommand("INSERT INTO Cuenta (NumeroCuenta, TipoCuenta, Saldo) VALUES (@num, @tipo, @saldo)", conn))
                    {
                        insert.Parameters.AddWithValue("@num", (object)numeroCuenta ?? DBNull.Value);
                        insert.Parameters.AddWithValue("@tipo", (object)tipoCuenta ?? DBNull.Value);
                        insert.Parameters.AddWithValue("@saldo", saldoInicial);
                        int rows = insert.ExecuteNonQuery();
                        if (rows > 0)
                        {
                            return new OperationResult { Success = true, Message = "Cuenta creada.", Saldo = saldoInicial };
                        }
                        return new OperationResult { Success = false, Message = "No se pudo crear la cuenta.", Saldo = 0m };
                    }
                }
                catch (Exception ex)
                {
                    Trace.WriteLine($"CrearCuentaEx: Error: {ex}");
                    return new OperationResult { Success = false, Message = "Error: " + ex.Message, Saldo = 0m };
                }
            }
        }
                            else
                            {
                                Trace.WriteLine($"VerificarSaldo: Saldo insuficiente ({saldoActual} < {montoCompra})");
                            }

        [WebMethod(Description = "Deposita en la cuenta y devuelve el saldo actual en un resultado estructurado.")]
        public OperationResult DepositarEx(string numeroCuenta, string tipoCuenta, decimal monto)
        {
            numeroCuenta = numeroCuenta?.Trim();
            tipoCuenta = tipoCuenta?.Trim();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    using (SqlCommand update = new SqlCommand("UPDATE Cuenta SET Saldo = Saldo + @monto WHERE NumeroCuenta = @num AND TipoCuenta = @tipo", conn))
                    {
                        update.Parameters.AddWithValue("@monto", monto);
                        update.Parameters.AddWithValue("@num", (object)numeroCuenta ?? DBNull.Value);
                        update.Parameters.AddWithValue("@tipo", (object)tipoCuenta ?? DBNull.Value);
                        int rows = update.ExecuteNonQuery();
                        if (rows == 0)
                        {
                            return new OperationResult { Success = false, Message = "Cuenta no encontrada.", Saldo = 0m };
                        }
                    }

                    using (SqlCommand sel = new SqlCommand("SELECT Saldo FROM Cuenta WHERE NumeroCuenta = @num AND TipoCuenta = @tipo", conn))
                    {
                        sel.Parameters.AddWithValue("@num", (object)numeroCuenta ?? DBNull.Value);
                        sel.Parameters.AddWithValue("@tipo", (object)tipoCuenta ?? DBNull.Value);
                        object resultado = sel.ExecuteScalar();
                        if (resultado != null && resultado != DBNull.Value)
                        {
                            decimal saldoActual = Convert.ToDecimal(resultado);
                            return new OperationResult { Success = true, Message = "Depósito realizado.", Saldo = saldoActual };
                        }
                        return new OperationResult { Success = true, Message = "Depósito realizado, pero no se pudo leer el saldo.", Saldo = 0m };
                    }
                }
                catch (Exception ex)
                {
                    Trace.WriteLine($"DepositarEx: Error: {ex}");
                    return new OperationResult { Success = false, Message = "Error: " + ex.Message, Saldo = 0m };
                }
            }
        }
                        }
                        else
                        {
                            Trace.WriteLine($"VerificarSaldo: No se encontró la cuenta {numeroCuenta} / {tipoCuenta}");
                        }
                    }
                    catch (Exception ex)
                    {
                        Trace.WriteLine($"VerificarSaldo: Error en la consulta: {ex}");
                        throw new Exception("Error en la consulta: " + ex.Message);
                    }
                }
            }

            return puedeComprar;
        }

        [WebMethod]
        public string VerificarSaldoParaCompraDiagnostico(string numeroCuenta, string tipoCuenta, decimal montoCompra)
        {
            numeroCuenta = numeroCuenta?.Trim();
            tipoCuenta = tipoCuenta?.Trim();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT Saldo FROM Cuenta WHERE NumeroCuenta = @num AND TipoCuenta = @tipo";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@num", (object)numeroCuenta ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@tipo", (object)tipoCuenta ?? DBNull.Value);

                    try
                    {
                        conn.Open();
                        object resultado = cmd.ExecuteScalar();

                        if (resultado == null || resultado == DBNull.Value)
                        {
                            return "No existe cuenta con los parámetros especificados.";
                        }

                        decimal saldoActual = Convert.ToDecimal(resultado);
                        bool puede = saldoActual >= montoCompra;
                        return $"Saldo={saldoActual}; MontoCompra={montoCompra}; PuedeComprar={puede}";
                    }
                    catch (Exception ex)
                    {
                        Trace.WriteLine($"VerificarSaldoDiagnostico: Error: {ex}");
                        return "Error en la consulta: " + ex.Message;
                    }
                }
            }
        }

        [WebMethod(Description="Crea una cuenta con saldo inicial.")]
        public string CrearCuenta(string numeroCuenta, string tipoCuenta, decimal saldoInicial)
        {
            numeroCuenta = numeroCuenta?.Trim();
            tipoCuenta = tipoCuenta?.Trim();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    using (SqlCommand check = new SqlCommand("SELECT COUNT(1) FROM Cuenta WHERE NumeroCuenta = @num AND TipoCuenta = @tipo", conn))
                    {
                        check.Parameters.AddWithValue("@num", (object)numeroCuenta ?? DBNull.Value);
                        check.Parameters.AddWithValue("@tipo", (object)tipoCuenta ?? DBNull.Value);
                        int existe = Convert.ToInt32(check.ExecuteScalar());
                        if (existe > 0)
                        {
                            return "La cuenta ya existe.";
                        }
                    }

                    using (SqlCommand insert = new SqlCommand("INSERT INTO Cuenta (NumeroCuenta, TipoCuenta, Saldo) VALUES (@num, @tipo, @saldo)", conn))
                    {
                        insert.Parameters.AddWithValue("@num", (object)numeroCuenta ?? DBNull.Value);
                        insert.Parameters.AddWithValue("@tipo", (object)tipoCuenta ?? DBNull.Value);
                        insert.Parameters.AddWithValue("@saldo", saldoInicial);
                        int rows = insert.ExecuteNonQuery();
                        if (rows > 0)
                        {
                            return $"Cuenta creada. Saldo inicial={saldoInicial}";
                        }
                        return "No se pudo crear la cuenta.";
                    }
                }
                catch (Exception ex)
                {
                    Trace.WriteLine($"CrearCuenta: Error: {ex}");
                    return "Error: " + ex.Message;
                }
            }
        }

        [WebMethod]
        public string Depositar(string numeroCuenta, string tipoCuenta, decimal monto)
        {
            numeroCuenta = numeroCuenta?.Trim();
            tipoCuenta = tipoCuenta?.Trim();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    using (SqlCommand update = new SqlCommand("UPDATE Cuenta SET Saldo = Saldo + @monto WHERE NumeroCuenta = @num AND TipoCuenta = @tipo", conn))
                    {
                        update.Parameters.AddWithValue("@monto", monto);
                        update.Parameters.AddWithValue("@num", (object)numeroCuenta ?? DBNull.Value);
                        update.Parameters.AddWithValue("@tipo", (object)tipoCuenta ?? DBNull.Value);
                        int rows = update.ExecuteNonQuery();
                        if (rows == 0)
                        {
                            return "Cuenta no encontrada.";
                        }
                    }

                    using (SqlCommand sel = new SqlCommand("SELECT Saldo FROM Cuenta WHERE NumeroCuenta = @num AND TipoCuenta = @tipo", conn))
                    {
                        sel.Parameters.AddWithValue("@num", (object)numeroCuenta ?? DBNull.Value);
                        sel.Parameters.AddWithValue("@tipo", (object)tipoCuenta ?? DBNull.Value);
                        object resultado = sel.ExecuteScalar();
                        if (resultado != null && resultado != DBNull.Value)
                        {
                            decimal saldoActual = Convert.ToDecimal(resultado);
                            return $"Depósito realizado. Saldo actual={saldoActual}";
                        }
                        return "Depósito realizado, pero no se pudo leer el saldo.";
                    }
                }
                catch (Exception ex)
                {
                    Trace.WriteLine($"Depositar: Error: {ex}");
                    return "Error: " + ex.Message;
                }
            }
        }
    }
}
